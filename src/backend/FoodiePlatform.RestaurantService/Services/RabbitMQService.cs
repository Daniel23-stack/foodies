using System.Text;
using System.Text.Json;
using FoodiePlatform.Shared.Messaging.Events;
using RabbitMQ.Client;

namespace FoodiePlatform.RestaurantService.Services;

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

    public void PublishRestaurantCreated(Guid restaurantId, Guid vendorId, string name)
    {
        var message = new RestaurantCreatedEvent
        {
            RestaurantId = restaurantId,
            VendorId = vendorId,
            Name = name,
            CreatedAt = DateTime.UtcNow
        };

        PublishMessage("restaurant.created", message);
    }

    public void PublishMenuUpdated(Guid restaurantId)
    {
        var message = new MenuUpdatedEvent
        {
            RestaurantId = restaurantId,
            UpdatedAt = DateTime.UtcNow
        };

        PublishMessage("menu.updated", message);
    }

    public void PublishRestaurantStatusChanged(Guid restaurantId, Shared.Common.Enums.RestaurantStatus status)
    {
        var message = new RestaurantStatusChangedEvent
        {
            RestaurantId = restaurantId,
            Status = status,
            UpdatedAt = DateTime.UtcNow
        };

        PublishMessage("restaurant.status.changed", message);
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

