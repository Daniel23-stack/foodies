namespace FoodiePlatform.TrackingService.DTOs;

public class LocationUpdateResponse
{
    public Guid Id { get; set; }
    public Guid DriverId { get; set; }
    public Guid? DeliveryId { get; set; }
    public Guid? OrderId { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public DateTime Timestamp { get; set; }
    public double? Speed { get; set; }
    public double? Heading { get; set; }
}

