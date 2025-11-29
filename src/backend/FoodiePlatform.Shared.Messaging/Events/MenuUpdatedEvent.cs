namespace FoodiePlatform.Shared.Messaging.Events;

public class MenuUpdatedEvent
{
    public Guid RestaurantId { get; set; }
    public DateTime UpdatedAt { get; set; }
}

