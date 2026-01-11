using System.Runtime.Serialization;

namespace SOAP_Order_Service.Contracts;

[DataContract(Namespace = "http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Contracts")]
public class GetOrderDetailsRequest
{
    [DataMember(Order = 1)]
    public int OrderId { get; set; }
}
