using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace FoodiePlatform.TrackingService.Models;

public class LocationUpdate
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public Guid Id { get; set; } = Guid.NewGuid();
    
    [BsonElement("driverId")]
    [BsonRepresentation(BsonType.String)]
    public Guid DriverId { get; set; }
    
    [BsonElement("deliveryId")]
    [BsonRepresentation(BsonType.String)]
    public Guid? DeliveryId { get; set; }
    
    [BsonElement("orderId")]
    [BsonRepresentation(BsonType.String)]
    public Guid? OrderId { get; set; }
    
    [BsonElement("latitude")]
    public double Latitude { get; set; }
    
    [BsonElement("longitude")]
    public double Longitude { get; set; }
    
    [BsonElement("timestamp")]
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    
    [BsonElement("speed")]
    public double? Speed { get; set; } // km/h
    
    [BsonElement("heading")]
    public double? Heading { get; set; } // degrees
}

