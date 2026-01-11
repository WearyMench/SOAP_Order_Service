using System.Runtime.Serialization;
using MongoDB.Bson.Serialization.Attributes;

namespace SOAP_Order_Service.Models;

[DataContract(Namespace = "http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Models")]
[BsonIgnoreExtraElements]
public class Order
{
    [BsonId]
    [BsonIgnoreIfDefault]
    [BsonElement("_id")]
    public MongoDB.Bson.ObjectId? MongoId { get; set; }

    [BsonElement("OrderId")]
    [DataMember(Order = 1)]
    public int OrderId { get; set; }

    [DataMember(Order = 2)]
    public int ClientId { get; set; }

    [DataMember(Order = 3)]
    public List<ProductItem> Products { get; set; } = new();

    [DataMember(Order = 4)]
    public Address Address { get; set; } = new();

    [DataMember(Order = 5)]
    public OrderStatus Status { get; set; }

    [DataMember(Order = 6)]
    public DateTime CreatedDate { get; set; }

    [DataMember(Order = 7)]
    public decimal Subtotal { get; set; }

    [DataMember(Order = 8)]
    public decimal Taxes { get; set; }

    [DataMember(Order = 9)]
    public decimal Discount { get; set; }

    [DataMember(Order = 10)]
    public decimal Shipping { get; set; }

    [DataMember(Order = 11)]
    public decimal Total { get; set; }
}
