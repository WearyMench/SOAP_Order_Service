using MongoDB.Driver;
using SOAP_Order_Service.Models;

namespace SOAP_Order_Service.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly IMongoCollection<Order> _orders;
    private readonly IMongoCollection<OrderCounter> _counters;
    private readonly IMongoDatabase _database;

    public OrderRepository(IMongoDatabase database)
    {
        _database = database;
        _orders = database.GetCollection<Order>("orders");
        _counters = database.GetCollection<OrderCounter>("counters");
    }

    public async Task<bool> IsConnectionHealthyAsync()
    {
        try
        {
            // Ping the database to check connection
            await _database.RunCommandAsync<MongoDB.Bson.BsonDocument>(
                new MongoDB.Bson.BsonDocument("ping", 1)
            );
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<Order?> GetByIdAsync(int orderId)
    {
        try
        {
            // Search by OrderId field (not _id)
            var filter = Builders<Order>.Filter.Eq(o => o.OrderId, orderId);
            return await _orders.Find(filter).FirstOrDefaultAsync();
        }
        catch (MongoConnectionException ex)
        {
            throw new InvalidOperationException($"MongoDB connection error: Unable to connect to database. Please check your connection string and network connectivity. {ex.Message}", ex);
        }
        catch (MongoServerException ex)
        {
            throw new InvalidOperationException($"MongoDB server error: {ex.Message}", ex);
        }
        catch (MongoException ex)
        {
            throw new InvalidOperationException($"MongoDB error: {ex.Message}", ex);
        }
    }

    public async Task<Order> CreateAsync(Order order)
    {
        try
        {
            await _orders.InsertOneAsync(order);
            return order;
        }
        catch (MongoWriteException ex) when (ex.WriteError?.Code == 11000)
        {
            throw new InvalidOperationException($"Duplicate order detected: Order with ID {order.OrderId} already exists", ex);
        }
        catch (MongoConnectionException ex)
        {
            throw new InvalidOperationException($"MongoDB connection error: Unable to connect to database. Please check your connection string and network connectivity. {ex.Message}", ex);
        }
        catch (MongoServerException ex)
        {
            throw new InvalidOperationException($"MongoDB server error: {ex.Message}", ex);
        }
        catch (MongoException ex)
        {
            throw new InvalidOperationException($"MongoDB error while creating order: {ex.Message}", ex);
        }
    }

    public async Task<Order> UpdateAsync(Order order)
    {
        try
        {
            // First, get the existing order to preserve its _id
            var existingOrder = await GetByIdAsync(order.OrderId);
            if (existingOrder != null && existingOrder.MongoId.HasValue)
            {
                order.MongoId = existingOrder.MongoId;
            }
            
            // Search by OrderId field (not _id)
            var filter = Builders<Order>.Filter.Eq(o => o.OrderId, order.OrderId);
            var result = await _orders.ReplaceOneAsync(filter, order);
            
            if (result.MatchedCount == 0)
            {
                throw new InvalidOperationException($"Order with ID {order.OrderId} not found for update");
            }
            
            return order;
        }
        catch (MongoConnectionException ex)
        {
            throw new InvalidOperationException($"MongoDB connection error: Unable to connect to database. Please check your connection string and network connectivity. {ex.Message}", ex);
        }
        catch (MongoServerException ex)
        {
            throw new InvalidOperationException($"MongoDB server error: {ex.Message}", ex);
        }
        catch (MongoException ex)
        {
            throw new InvalidOperationException($"MongoDB error while updating order: {ex.Message}", ex);
        }
    }

    public async Task<int> GetNextOrderIdAsync()
    {
        try
        {
            var filter = Builders<OrderCounter>.Filter.Eq(c => c.Id, "orderId");
            var update = Builders<OrderCounter>.Update.Inc(c => c.Sequence, 1);
            var options = new FindOneAndUpdateOptions<OrderCounter>
            {
                IsUpsert = true,
                ReturnDocument = ReturnDocument.After
            };

            var counter = await _counters.FindOneAndUpdateAsync(filter, update, options);
            return counter.Sequence;
        }
        catch (MongoConnectionException ex)
        {
            throw new InvalidOperationException($"MongoDB connection error: Unable to connect to database. Please check your connection string and network connectivity. {ex.Message}", ex);
        }
        catch (MongoServerException ex)
        {
            throw new InvalidOperationException($"MongoDB server error: {ex.Message}", ex);
        }
        catch (MongoException ex)
        {
            throw new InvalidOperationException($"MongoDB error while generating order ID: {ex.Message}", ex);
        }
    }
}

public class OrderCounter
{
    public string Id { get; set; } = "orderId";
    public int Sequence { get; set; } = 0;
}
