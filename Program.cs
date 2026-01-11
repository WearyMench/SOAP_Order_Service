using CoreWCF;
using CoreWCF.Configuration;
using CoreWCF.Channels;
using CoreWCF.Description;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using SOAP_Order_Service.Repositories;
using SOAP_Order_Service.Services;

var builder = WebApplication.CreateBuilder(args);

// Determine if we're in development
var isDevelopment = builder.Environment.IsDevelopment();

// Configure MongoDB
var mongoConnectionString = builder.Configuration["MongoDB:ConnectionString"] ?? "mongodb://localhost:27017";
var mongoDatabaseName = builder.Configuration["MongoDB:DatabaseName"] ?? "OrderServiceDB";

var mongoClient = new MongoClient(mongoConnectionString);
var mongoDatabase = mongoClient.GetDatabase(mongoDatabaseName);

// Register MongoDB and repositories
builder.Services.AddSingleton<IMongoDatabase>(mongoDatabase);
builder.Services.AddSingleton<IMongoClient>(mongoClient);
builder.Services.AddScoped<IOrderRepository, OrderRepository>();

// Add CoreWCF
builder.Services.AddServiceModelServices();
builder.Services.AddServiceModelMetadata();
builder.Services.AddSingleton<IServiceBehavior, UseRequestHeadersForMetadataAddressBehavior>();

// Register the service - CoreWCF will resolve it from DI container
builder.Services.AddScoped<OrderService>();

var app = builder.Build();

// Add health check endpoint
app.MapGet("/health", async (IOrderRepository repository) =>
{
    try
    {
        var isHealthy = await repository.IsConnectionHealthyAsync();
        if (isHealthy)
        {
            return Results.Ok(new { status = "healthy", timestamp = DateTime.UtcNow });
        }
        return Results.StatusCode(503);
    }
    catch
    {
        return Results.StatusCode(503);
    }
});

// Configure SOAP endpoint with BasicHttpBinding (SOAP 1.1)
app.UseServiceModel(serviceBuilder =>
{
    serviceBuilder.AddService<OrderService>(serviceOptions =>
    {
        // Only include exception details in development for security
        serviceOptions.DebugBehavior.IncludeExceptionDetailInFaults = isDevelopment;
    });

    serviceBuilder.AddServiceEndpoint<OrderService, IOrderService>(
        new BasicHttpBinding(BasicHttpSecurityMode.None),
        "/OrderService.svc"
    );

    // Configure service host with dependency injection
    serviceBuilder.ConfigureServiceHostBase<OrderService>(serviceHost =>
    {
        // Set instance provider to use DI
        var instanceProvider = new OrderServiceInstanceProvider(app.Services);
        foreach (var channelDispatcher in serviceHost.ChannelDispatchers)
        {
            if (channelDispatcher is CoreWCF.Dispatcher.ChannelDispatcher coreDispatcher)
            {
                foreach (var endpointDispatcher in coreDispatcher.Endpoints)
                {
                    endpointDispatcher.DispatchRuntime.InstanceProvider = instanceProvider;
                }
            }
        }
        
        // Configure metadata for WSDL
        var serviceMetadataBehavior = serviceHost.Description.Behaviors.Find<ServiceMetadataBehavior>();
        if (serviceMetadataBehavior == null)
        {
            serviceMetadataBehavior = new ServiceMetadataBehavior();
            serviceHost.Description.Behaviors.Add(serviceMetadataBehavior);
        }
        serviceMetadataBehavior.HttpGetEnabled = true;
    });
});

// Validate MongoDB connection on startup (non-blocking)
_ = Task.Run(async () =>
{
    try
    {
        await Task.Delay(1000); // Wait a bit for the app to fully start
        using var scope = app.Services.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IOrderRepository>();
        var isHealthy = await repository.IsConnectionHealthyAsync();
        
        if (isHealthy)
        {
            Console.WriteLine($"[MongoDB] Connection validated successfully to database: {mongoDatabaseName}");
        }
        else
        {
            Console.WriteLine($"[MongoDB] WARNING: Connection validation failed. Please check your MongoDB connection string.");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[MongoDB] WARNING: Could not validate connection: {ex.Message}");
        Console.WriteLine("[MongoDB] The service will continue, but database operations may fail.");
    }
});

app.Run();
