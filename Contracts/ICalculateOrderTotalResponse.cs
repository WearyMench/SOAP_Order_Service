using System.Runtime.Serialization;

namespace SOAP_Order_Service.Contracts;

[DataContract(Namespace = "http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Contracts")]
public class CalculateOrderTotalResponse
{
    [DataMember(Order = 1)]
    public decimal Subtotal { get; set; }

    [DataMember(Order = 2)]
    public decimal Taxes { get; set; }

    [DataMember(Order = 3)]
    public decimal Discount { get; set; }

    [DataMember(Order = 4)]
    public decimal Shipping { get; set; }

    [DataMember(Order = 5)]
    public decimal Total { get; set; }
}
