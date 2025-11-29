namespace FoodiePlatform.Shared.Messaging.Events;

public class DeliveryCompletedEvent
{
    public Guid DeliveryId { get; set; }
    public Guid OrderId { get; set; }
    public Guid DriverId { get; set; }
    public DateTime CompletedAt { get; set; }
}

