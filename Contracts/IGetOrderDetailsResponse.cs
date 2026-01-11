using System.Runtime.Serialization;
using SOAP_Order_Service.Models;

namespace SOAP_Order_Service.Contracts;

[DataContract(Namespace = "http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Contracts")]
public class GetOrderDetailsResponse
{
    [DataMember(Order = 1)]
    public Order Order { get; set; } = new();
}
