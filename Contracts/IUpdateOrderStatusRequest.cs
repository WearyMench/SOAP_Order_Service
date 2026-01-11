using System.Runtime.Serialization;
using SOAP_Order_Service.Models;

namespace SOAP_Order_Service.Contracts;

[DataContract(Namespace = "http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Contracts")]
public class UpdateOrderStatusRequest
{
    [DataMember(Order = 1)]
    public int OrderId { get; set; }

    [DataMember(Order = 2)]
    public OrderStatus NewStatus { get; set; }
}
