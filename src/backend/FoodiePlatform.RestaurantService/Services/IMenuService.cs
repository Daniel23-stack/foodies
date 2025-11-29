namespace FoodiePlatform.RestaurantService.Services;

public interface IMenuService
{
    Task<MenuDocument?> GetMenuAsync(Guid restaurantId, string? lang = null);
    Task CreateMenuAsync(Guid restaurantId, MenuDocument menu);
    Task UpdateMenuAsync(Guid restaurantId, MenuDocument menu);
}

