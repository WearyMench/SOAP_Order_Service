using System.Runtime.Serialization;

namespace SOAP_Order_Service.Models;

[DataContract(Namespace = "http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Models")]
public class ProductItem
{
    [DataMember(Order = 1)]
    public int ProductId { get; set; }

    [DataMember(Order = 2)]
    public int Quantity { get; set; }

    [DataMember(Order = 3)]
    public decimal UnitPrice { get; set; }
}
