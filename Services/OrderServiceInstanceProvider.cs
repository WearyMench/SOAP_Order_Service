using CoreWCF;
using CoreWCF.Dispatcher;
using CoreWCF.Channels;
using Microsoft.Extensions.DependencyInjection;
using SOAP_Order_Service.Repositories;

namespace SOAP_Order_Service.Services;

public class OrderServiceInstanceProvider : IInstanceProvider
{
    private readonly IServiceProvider _serviceProvider;

    public OrderServiceInstanceProvider(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public object GetInstance(InstanceContext instanceContext)
    {
        return GetInstance(instanceContext, null);
    }

    public object GetInstance(InstanceContext instanceContext, Message? message)
    {
        // Create a scope for this request
        var scope = _serviceProvider.CreateScope();
        instanceContext.Extensions.Add(new ScopeExtension(scope));
        
        // Resolve the service with its dependencies
        var repository = scope.ServiceProvider.GetRequiredService<IOrderRepository>();
        return new OrderService(repository);
    }

    public void ReleaseInstance(InstanceContext instanceContext, object instance)
    {
        // Dispose the scope when the instance is released
        var extension = instanceContext.Extensions.Find<ScopeExtension>();
        extension?.Scope?.Dispose();
    }
}

public class ScopeExtension : IExtension<InstanceContext>
{
    public IServiceScope Scope { get; }

    public ScopeExtension(IServiceScope scope)
    {
        Scope = scope;
    }

    public void Attach(InstanceContext owner) { }
    public void Detach(InstanceContext owner) { }
}
