using CoreWCF;
using SOAP_Order_Service.Contracts;

namespace SOAP_Order_Service.Services;

[ServiceContract(Namespace = "http://soaporderservice.com/")]
public interface IOrderService
{
    [OperationContract(Action = "http://soaporderservice.com/IOrderService/CreateOrder", ReplyAction = "http://soaporderservice.com/IOrderService/CreateOrderResponse")]
    Task<CreateOrderResponse> CreateOrder(CreateOrderRequest request);

    [OperationContract(Action = "http://soaporderservice.com/IOrderService/CalculateOrderTotal", ReplyAction = "http://soaporderservice.com/IOrderService/CalculateOrderTotalResponse")]
    Task<CalculateOrderTotalResponse> CalculateOrderTotal(CalculateOrderTotalRequest request);

    [OperationContract(Action = "http://soaporderservice.com/IOrderService/UpdateOrderStatus", ReplyAction = "http://soaporderservice.com/IOrderService/UpdateOrderStatusResponse")]
    Task<UpdateOrderStatusResponse> UpdateOrderStatus(UpdateOrderStatusRequest request);

    [OperationContract(Action = "http://soaporderservice.com/IOrderService/GetOrderDetails", ReplyAction = "http://soaporderservice.com/IOrderService/GetOrderDetailsResponse")]
    Task<GetOrderDetailsResponse> GetOrderDetails(GetOrderDetailsRequest request);
}
