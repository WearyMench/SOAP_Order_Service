using SOAP_Order_Service.Models;

namespace SOAP_Order_Service.Repositories;

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(int orderId);
    Task<Order> CreateAsync(Order order);
    Task<Order> UpdateAsync(Order order);
    Task<int> GetNextOrderIdAsync();
    Task<bool> IsConnectionHealthyAsync();
}
