namespace FoodiePlatform.Shared.Messaging.Events;

public class LocationUpdatedEvent
{
    public Guid DriverId { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public DateTime Timestamp { get; set; }
    public Guid? DeliveryId { get; set; }
}

