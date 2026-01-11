using System.Runtime.Serialization;

namespace SOAP_Order_Service.Models;

[DataContract(Namespace = "http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Models")]
public class Address
{
    [DataMember(Order = 1)]
    public string Street { get; set; } = string.Empty;

    [DataMember(Order = 2)]
    public string City { get; set; } = string.Empty;

    [DataMember(Order = 3)]
    public string State { get; set; } = string.Empty;

    [DataMember(Order = 4)]
    public string ZipCode { get; set; } = string.Empty;

    [DataMember(Order = 5)]
    public string Country { get; set; } = string.Empty;
}
