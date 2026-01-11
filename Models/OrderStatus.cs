using System.Runtime.Serialization;

namespace SOAP_Order_Service.Models;

[DataContract(Namespace = "http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Models")]
public enum OrderStatus
{
    [EnumMember]
    CREATED,
    [EnumMember]
    PAID,
    [EnumMember]
    SHIPPED,
    [EnumMember]
    DELIVERED
}
