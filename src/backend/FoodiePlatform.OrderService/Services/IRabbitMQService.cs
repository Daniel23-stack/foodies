using FoodiePlatform.Shared.Common.Enums;

namespace FoodiePlatform.OrderService.Services;

public interface IRabbitMQService
{
    void PublishOrderCreated(Guid orderId, Guid customerId, Guid restaurantId, decimal totalAmount, string deliveryAddress);
    void PublishOrderStatusUpdated(Guid orderId, OrderStatus status, Guid? driverId = null);
    void PublishOrderCancelled(Guid orderId, Guid customerId, Guid restaurantId, string reason);
}

