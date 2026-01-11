using System.Runtime.Serialization;
using SOAP_Order_Service.Models;

namespace SOAP_Order_Service.Contracts;

[DataContract(Namespace = "http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Contracts")]
public class CreateOrderRequest
{
    [DataMember(Order = 1)]
    public int ClientId { get; set; }

    [DataMember(Order = 2)]
    public List<ProductItem> Products { get; set; } = new();

    [DataMember(Order = 3)]
    public Address Address { get; set; } = new();
}
