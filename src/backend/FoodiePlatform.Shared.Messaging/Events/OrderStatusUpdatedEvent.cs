using FoodiePlatform.Shared.Common.Enums;

namespace FoodiePlatform.Shared.Messaging.Events;

public class OrderStatusUpdatedEvent
{
    public Guid OrderId { get; set; }
    public OrderStatus Status { get; set; }
    public DateTime UpdatedAt { get; set; }
    public Guid? DriverId { get; set; }
}

