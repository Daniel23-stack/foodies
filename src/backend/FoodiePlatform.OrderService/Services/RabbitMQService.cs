using System.Text;
using System.Text.Json;
using FoodiePlatform.Shared.Messaging.Events;
using RabbitMQ.Client;

namespace FoodiePlatform.OrderService.Services;

public class RabbitMQService : IRabbitMQService, IDisposable
{
    private readonly IConnection _connection;
    private readonly IModel _channel;
    private const string ExchangeName = "foodie_events";

    public RabbitMQService(IConfiguration configuration)
    {
        var factory = new ConnectionFactory
        {
            HostName = configuration["RabbitMQ:HostName"] ?? "localhost",
            UserName = configuration["RabbitMQ:UserName"] ?? "foodie_user",
            Password = configuration["RabbitMQ:Password"] ?? "foodie_password",
            Port = int.Parse(configuration["RabbitMQ:Port"] ?? "5672")
        };

        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();
        _channel.ExchangeDeclare(ExchangeName, ExchangeType.Topic, durable: true);
    }

    public void PublishOrderCreated(Guid orderId, Guid customerId, Guid restaurantId, decimal totalAmount, string deliveryAddress)
    {
        var message = new OrderCreatedEvent
        {
            OrderId = orderId,
            CustomerId = customerId,
            RestaurantId = restaurantId,
            TotalAmount = totalAmount,
            DeliveryAddress = deliveryAddress,
            CreatedAt = DateTime.UtcNow
        };

        PublishMessage("order.created", message);
    }

    public void PublishOrderStatusUpdated(Guid orderId, Shared.Common.Enums.OrderStatus status, Guid? driverId = null)
    {
        var message = new OrderStatusUpdatedEvent
        {
            OrderId = orderId,
            Status = status,
            DriverId = driverId,
            UpdatedAt = DateTime.UtcNow
        };

        PublishMessage("order.status.updated", message);
    }

    public void PublishOrderCancelled(Guid orderId, Guid customerId, Guid restaurantId, string reason)
    {
        var message = new OrderCancelledEvent
        {
            OrderId = orderId,
            CustomerId = customerId,
            RestaurantId = restaurantId,
            Reason = reason,
            CancelledAt = DateTime.UtcNow
        };

        PublishMessage("order.cancelled", message);
    }

    private void PublishMessage(string routingKey, object message)
    {
        var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));
        _channel.BasicPublish(
            exchange: ExchangeName,
            routingKey: routingKey,
            basicProperties: null,
            body: body);
    }

    public void Dispose()
    {
        _channel?.Close();
        _connection?.Close();
        _channel?.Dispose();
        _connection?.Dispose();
    }
}

