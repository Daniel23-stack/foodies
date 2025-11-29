namespace FoodiePlatform.RestaurantService.Services;

public interface IRabbitMQService
{
    void PublishRestaurantCreated(Guid restaurantId, Guid vendorId, string name);
    void PublishMenuUpdated(Guid restaurantId);
    void PublishRestaurantStatusChanged(Guid restaurantId, Shared.Common.Enums.RestaurantStatus status);
}

