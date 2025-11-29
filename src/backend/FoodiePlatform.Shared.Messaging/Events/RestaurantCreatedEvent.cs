namespace FoodiePlatform.Shared.Messaging.Events;

public class RestaurantCreatedEvent
{
    public Guid RestaurantId { get; set; }
    public Guid VendorId { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

