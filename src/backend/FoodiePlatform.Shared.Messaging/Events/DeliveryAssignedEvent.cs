namespace FoodiePlatform.Shared.Messaging.Events;

public class DeliveryAssignedEvent
{
    public Guid DeliveryId { get; set; }
    public Guid OrderId { get; set; }
    public Guid DriverId { get; set; }
    public DateTime AssignedAt { get; set; }
}

