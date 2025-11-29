namespace FoodiePlatform.Shared.Messaging.Events;

public class NotificationRequestedEvent
{
    public Guid UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string NotificationType { get; set; } = string.Empty; // OrderUpdate, Promotion, etc.
    public Dictionary<string, string>? Data { get; set; }
}

