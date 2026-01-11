using CoreWCF;
using SOAP_Order_Service.Contracts;
using SOAP_Order_Service.Models;
using SOAP_Order_Service.Repositories;

namespace SOAP_Order_Service.Services;

[ServiceBehavior(InstanceContextMode = InstanceContextMode.PerCall, IncludeExceptionDetailInFaults = false)]
public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private const decimal TAX_RATE = 0.16m; // 16% tax rate
    private const decimal DISCOUNT_THRESHOLD = 1000m; // Discount threshold if total > 1000
    private const decimal DISCOUNT_RATE = 0.10m; // 10% discount rate
    private const decimal SHIPPING_COST = 50m; // Fixed shipping cost

    public OrderService(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<CreateOrderResponse> CreateOrder(CreateOrderRequest request)
    {
        if (request == null)
            throw new FaultException("Request cannot be null");

        // Validate ClientId
        if (request.ClientId <= 0)
            throw new FaultException("ClientId must be a positive integer greater than zero");

        // Validate Products
        if (request.Products == null)
            throw new FaultException("Products list cannot be null");

        if (request.Products.Count == 0)
            throw new FaultException("At least one product is required to create an order");

        if (request.Products.Count > 100)
            throw new FaultException("Maximum of 100 products allowed per order");

        // Validate each product
        var productIds = new HashSet<int>();
        for (int i = 0; i < request.Products.Count; i++)
        {
            var product = request.Products[i];
            if (product == null)
                throw new FaultException($"Product at index {i} cannot be null");

            if (product.ProductId <= 0)
                throw new FaultException($"Product at index {i}: ProductId must be a positive integer greater than zero");

            // Check for duplicate ProductIds
            if (productIds.Contains(product.ProductId))
                throw new FaultException($"Duplicate ProductId {product.ProductId} found. Each product in an order must have a unique ProductId");

            productIds.Add(product.ProductId);

            if (product.Quantity <= 0)
                throw new FaultException($"Product at index {i}: Quantity must be a positive integer greater than zero");

            if (product.Quantity > 10000)
                throw new FaultException($"Product at index {i}: Quantity cannot exceed 10,000 units");

            if (product.UnitPrice < 0)
                throw new FaultException($"Product at index {i}: UnitPrice cannot be negative");

            if (product.UnitPrice > 1000000)
                throw new FaultException($"Product at index {i}: UnitPrice cannot exceed $1,000,000");

            // Validate that quantity * unitPrice doesn't cause overflow
            try
            {
                var lineTotal = product.Quantity * product.UnitPrice;
                if (lineTotal > 100000000) // $100 million limit per line item
                    throw new FaultException($"Product at index {i}: Line total (Quantity × UnitPrice) cannot exceed $100,000,000");
            }
            catch (OverflowException)
            {
                throw new FaultException($"Product at index {i}: Line total (Quantity × UnitPrice) calculation resulted in overflow");
            }
        }

        // Validate Address
        if (request.Address == null)
            throw new FaultException("Address is required");

        if (string.IsNullOrWhiteSpace(request.Address.Street))
            throw new FaultException("Address Street is required and cannot be empty");

        if (string.IsNullOrWhiteSpace(request.Address.City))
            throw new FaultException("Address City is required and cannot be empty");

        if (string.IsNullOrWhiteSpace(request.Address.State))
            throw new FaultException("Address State is required and cannot be empty");

        if (string.IsNullOrWhiteSpace(request.Address.Country))
            throw new FaultException("Address Country is required and cannot be empty");

        if (string.IsNullOrWhiteSpace(request.Address.ZipCode))
            throw new FaultException("Address ZipCode is required and cannot be empty");

        // Validate string lengths
        if (request.Address.Street.Length > 200)
            throw new FaultException("Address Street cannot exceed 200 characters");

        if (request.Address.City.Length > 100)
            throw new FaultException("Address City cannot exceed 100 characters");

        if (request.Address.State.Length > 100)
            throw new FaultException("Address State cannot exceed 100 characters");

        if (request.Address.Country.Length > 100)
            throw new FaultException("Address Country cannot exceed 100 characters");

        if (request.Address.ZipCode.Length > 20)
            throw new FaultException("Address ZipCode cannot exceed 20 characters");

        try
        {
            var orderId = await _orderRepository.GetNextOrderIdAsync();
            var order = new Order
            {
                OrderId = orderId,
                ClientId = request.ClientId,
                Products = new List<ProductItem>(request.Products),
                Address = request.Address,
                Status = OrderStatus.CREATED,
                CreatedDate = DateTime.UtcNow
            };

            await _orderRepository.CreateAsync(order);

            return new CreateOrderResponse
            {
                OrderId = order.OrderId,
                Status = order.Status,
                CreatedDate = order.CreatedDate
            };
        }
        catch (FaultException)
        {
            throw; // Re-throw SOAP faults as-is
        }
        catch (InvalidOperationException ex)
        {
            // MongoDB-specific errors
            if (ex.Message.Contains("MongoDB connection error") || ex.Message.Contains("Unable to connect"))
            {
                throw new FaultException("Database connection error: Unable to connect to MongoDB. Please check your connection settings and ensure MongoDB is accessible.");
            }
            throw new FaultException($"Database error while creating order: {ex.Message}");
        }
        catch (Exception ex)
        {
            throw new FaultException($"Error creating order. Please try again or contact support if the problem persists. Details: {ex.Message}");
        }
    }

    public async Task<CalculateOrderTotalResponse> CalculateOrderTotal(CalculateOrderTotalRequest request)
    {
        if (request == null)
            throw new FaultException("Request cannot be null");

        if (request.OrderId <= 0)
            throw new FaultException("OrderId must be a positive integer greater than zero");

        Order? order;
        try
        {
            order = await _orderRepository.GetByIdAsync(request.OrderId);
        }
        catch (InvalidOperationException ex)
        {
            // MongoDB-specific errors
            if (ex.Message.Contains("MongoDB connection error") || ex.Message.Contains("Unable to connect"))
            {
                throw new FaultException("Database connection error: Unable to connect to MongoDB. Please check your connection settings and ensure MongoDB is accessible.");
            }
            throw new FaultException($"Database error while retrieving order: {ex.Message}");
        }
        catch (Exception ex)
        {
            throw new FaultException($"Error retrieving order with ID {request.OrderId}: {ex.Message}");
        }

        if (order == null)
            throw new FaultException($"Order with ID {request.OrderId} not found");

        if (order.Products == null || order.Products.Count == 0)
            throw new FaultException($"Order with ID {request.OrderId} has no products and cannot calculate total");

        // Calculate subtotal with validation
        decimal subtotal;
        try
        {
            subtotal = order.Products.Sum(p => p.UnitPrice * p.Quantity);
            if (subtotal < 0)
                throw new FaultException($"Order with ID {request.OrderId} has invalid product data resulting in negative subtotal");
        }
        catch (OverflowException)
        {
            throw new FaultException($"Order with ID {request.OrderId}: Subtotal calculation resulted in overflow. Please reduce product quantities or prices");
        }

        // Calculate taxes
        decimal taxes;
        try
        {
            taxes = subtotal * TAX_RATE;
        }
        catch (OverflowException)
        {
            throw new FaultException($"Order with ID {request.OrderId}: Tax calculation resulted in overflow");
        }

        // Calculate discount (if subtotal > threshold)
        decimal discount = 0;
        if (subtotal > DISCOUNT_THRESHOLD)
        {
            try
            {
                discount = subtotal * DISCOUNT_RATE;
            }
            catch (OverflowException)
            {
                throw new FaultException($"Order with ID {request.OrderId}: Discount calculation resulted in overflow");
            }
        }

        // Calculate total before shipping
        decimal totalBeforeShipping;
        try
        {
            totalBeforeShipping = subtotal + taxes - discount;
            if (totalBeforeShipping < 0)
                throw new FaultException($"Order with ID {request.OrderId}: Calculated total before shipping is negative");
        }
        catch (OverflowException)
        {
            throw new FaultException($"Order with ID {request.OrderId}: Total calculation resulted in overflow");
        }

        // Calculate shipping
        decimal shipping = SHIPPING_COST;

        // Final total
        decimal total;
        try
        {
            total = totalBeforeShipping + shipping;
            if (total < 0)
                throw new FaultException($"Order with ID {request.OrderId}: Final total is negative");
        }
        catch (OverflowException)
        {
            throw new FaultException($"Order with ID {request.OrderId}: Final total calculation resulted in overflow");
        }

        // Update order with calculations
        order.Subtotal = subtotal;
        order.Taxes = taxes;
        order.Discount = discount;
        order.Shipping = shipping;
        order.Total = total;

        try
        {
            await _orderRepository.UpdateAsync(order);
        }
        catch (InvalidOperationException ex)
        {
            // MongoDB-specific errors
            if (ex.Message.Contains("MongoDB connection error") || ex.Message.Contains("Unable to connect"))
            {
                throw new FaultException("Database connection error: Unable to connect to MongoDB. Please check your connection settings and ensure MongoDB is accessible.");
            }
            throw new FaultException($"Database error while updating order: {ex.Message}");
        }
        catch (Exception ex)
        {
            throw new FaultException($"Error updating order with ID {request.OrderId}: {ex.Message}");
        }

        return new CalculateOrderTotalResponse
        {
            Subtotal = subtotal,
            Taxes = taxes,
            Discount = discount,
            Shipping = shipping,
            Total = total
        };
    }

    public async Task<UpdateOrderStatusResponse> UpdateOrderStatus(UpdateOrderStatusRequest request)
    {
        if (request == null)
            throw new FaultException("Request cannot be null");

        if (request.OrderId <= 0)
            throw new FaultException("OrderId must be a positive integer greater than zero");

        // Validate NewStatus is a valid enum value
        if (!Enum.IsDefined(typeof(OrderStatus), request.NewStatus))
            throw new FaultException($"Invalid OrderStatus value: {request.NewStatus}. Valid values are: CREATED, PAID, SHIPPED, DELIVERED");

        Order? order;
        try
        {
            order = await _orderRepository.GetByIdAsync(request.OrderId);
        }
        catch (InvalidOperationException ex)
        {
            // MongoDB-specific errors
            if (ex.Message.Contains("MongoDB connection error") || ex.Message.Contains("Unable to connect"))
            {
                throw new FaultException("Database connection error: Unable to connect to MongoDB. Please check your connection settings and ensure MongoDB is accessible.");
            }
            throw new FaultException($"Database error while retrieving order: {ex.Message}");
        }
        catch (Exception ex)
        {
            throw new FaultException($"Error retrieving order with ID {request.OrderId}: {ex.Message}");
        }

        if (order == null)
            throw new FaultException($"Order with ID {request.OrderId} not found");

        // Validate that order is not already delivered
        if (order.Status == OrderStatus.DELIVERED)
            throw new FaultException($"Cannot change status of an already delivered order (OrderId: {request.OrderId}, Current Status: {order.Status})");

        // Check if trying to set the same status
        if (order.Status == request.NewStatus)
            throw new FaultException($"Order with ID {request.OrderId} is already in status {request.NewStatus}");

        // Validate valid status transitions
        var validTransitions = new Dictionary<OrderStatus, List<OrderStatus>>
        {
            { OrderStatus.CREATED, new List<OrderStatus> { OrderStatus.PAID } },
            { OrderStatus.PAID, new List<OrderStatus> { OrderStatus.SHIPPED } },
            { OrderStatus.SHIPPED, new List<OrderStatus> { OrderStatus.DELIVERED } },
            { OrderStatus.DELIVERED, new List<OrderStatus>() } // Cannot change from DELIVERED
        };

        var currentStatus = order.Status;
        var newStatus = request.NewStatus;

        if (!validTransitions.ContainsKey(currentStatus) ||
            !validTransitions[currentStatus].Contains(newStatus))
        {
            throw new FaultException(
                $"Invalid status transition: {currentStatus} → {newStatus}. " +
                $"Valid transitions from {currentStatus}: {string.Join(", ", validTransitions[currentStatus])}"
            );
        }

        // Update status
        var previousStatus = order.Status;
        order.Status = newStatus;

        try
        {
            await _orderRepository.UpdateAsync(order);
        }
        catch (InvalidOperationException ex)
        {
            // MongoDB-specific errors
            if (ex.Message.Contains("MongoDB connection error") || ex.Message.Contains("Unable to connect"))
            {
                throw new FaultException("Database connection error: Unable to connect to MongoDB. Please check your connection settings and ensure MongoDB is accessible.");
            }
            throw new FaultException($"Database error while updating order status: {ex.Message}");
        }
        catch (Exception ex)
        {
            throw new FaultException($"Error updating order status for OrderId {request.OrderId}: {ex.Message}");
        }

        return new UpdateOrderStatusResponse
        {
            OrderId = order.OrderId,
            PreviousStatus = previousStatus,
            NewStatus = newStatus,
            Success = true
        };
    }

    public async Task<GetOrderDetailsResponse> GetOrderDetails(GetOrderDetailsRequest request)
    {
        if (request == null)
            throw new FaultException("Request cannot be null");

        if (request.OrderId <= 0)
            throw new FaultException("OrderId must be a positive integer greater than zero");

        Order? order;
        try
        {
            order = await _orderRepository.GetByIdAsync(request.OrderId);
        }
        catch (InvalidOperationException ex)
        {
            // MongoDB-specific errors
            if (ex.Message.Contains("MongoDB connection error") || ex.Message.Contains("Unable to connect"))
            {
                throw new FaultException("Database connection error: Unable to connect to MongoDB. Please check your connection settings and ensure MongoDB is accessible.");
            }
            throw new FaultException($"Database error while retrieving order: {ex.Message}");
        }
        catch (Exception ex)
        {
            throw new FaultException($"Error retrieving order with ID {request.OrderId}: {ex.Message}");
        }

        if (order == null)
            throw new FaultException($"Order with ID {request.OrderId} not found");

        return new GetOrderDetailsResponse
        {
            Order = order
        };
    }
}
