using FoodiePlatform.Shared.Common.Enums;

namespace FoodiePlatform.Shared.Messaging.Events;

public class RestaurantStatusChangedEvent
{
    public Guid RestaurantId { get; set; }
    public RestaurantStatus Status { get; set; }
    public DateTime UpdatedAt { get; set; }
}

