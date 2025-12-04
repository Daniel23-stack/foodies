using FoodiePlatform.Shared.Messaging.Events;

namespace FoodiePlatform.DeliveryService.Services;

public interface IRabbitMQService
{
    void PublishDeliveryAssigned(DeliveryAssignedEvent deliveryAssignedEvent);
    void PublishDeliveryCompleted(DeliveryCompletedEvent deliveryCompletedEvent);
    void PublishLocationUpdated(LocationUpdatedEvent locationUpdatedEvent);
}

