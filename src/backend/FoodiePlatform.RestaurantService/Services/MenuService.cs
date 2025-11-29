using MongoDB.Driver;
using FoodiePlatform.RestaurantService.Models;

namespace FoodiePlatform.RestaurantService.Services;

public class MenuService : IMenuService
{
    private readonly IMongoCollection<MenuDocument> _menus;

    public MenuService(IMongoDatabase mongoDatabase)
    {
        _menus = mongoDatabase.GetCollection<MenuDocument>("menus");
    }

    public async Task<MenuDocument?> GetMenuAsync(Guid restaurantId, string? lang = null)
    {
        var filter = Builders<MenuDocument>.Filter.Eq(m => m.RestaurantId, restaurantId);
        var menu = await _menus.Find(filter).FirstOrDefaultAsync();
        
        if (menu != null && !string.IsNullOrEmpty(lang))
        {
            // Apply language filter to menu items
            // This is a simplified version - in production, you'd have proper translation handling
        }
        
        return menu;
    }

    public async Task CreateMenuAsync(Guid restaurantId, MenuDocument menu)
    {
        menu.RestaurantId = restaurantId;
        menu.CreatedAt = DateTime.UtcNow;
        menu.UpdatedAt = DateTime.UtcNow;
        await _menus.InsertOneAsync(menu);
    }

    public async Task UpdateMenuAsync(Guid restaurantId, MenuDocument menu)
    {
        var filter = Builders<MenuDocument>.Filter.Eq(m => m.RestaurantId, restaurantId);
        menu.UpdatedAt = DateTime.UtcNow;
        await _menus.ReplaceOneAsync(filter, menu);
    }
}

