using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace FoodiePlatform.RestaurantService.Models;

public class MenuDocument
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public Guid Id { get; set; } = Guid.NewGuid();
    
    [BsonElement("restaurantId")]
    [BsonRepresentation(BsonType.String)]
    public Guid RestaurantId { get; set; }
    
    [BsonElement("categories")]
    public List<MenuCategory> Categories { get; set; } = new();
    
    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; }
    
    [BsonElement("updatedAt")]
    public DateTime UpdatedAt { get; set; }
}

public class MenuCategory
{
    [BsonElement("id")]
    [BsonRepresentation(BsonType.String)]
    public Guid Id { get; set; } = Guid.NewGuid();
    
    [BsonElement("name")]
    public Dictionary<string, string> Name { get; set; } = new(); // Multi-language support
    
    [BsonElement("items")]
    public List<MenuItem> Items { get; set; } = new();
}

public class MenuItem
{
    [BsonElement("id")]
    [BsonRepresentation(BsonType.String)]
    public Guid Id { get; set; } = Guid.NewGuid();
    
    [BsonElement("name")]
    public Dictionary<string, string> Name { get; set; } = new(); // Multi-language support
    
    [BsonElement("description")]
    public Dictionary<string, string> Description { get; set; } = new(); // Multi-language support
    
    [BsonElement("price")]
    public decimal Price { get; set; }
    
    [BsonElement("imageUrl")]
    public string? ImageUrl { get; set; }
    
    [BsonElement("isAvailable")]
    public bool IsAvailable { get; set; } = true;
    
    [BsonElement("preparationTime")]
    public int PreparationTimeMinutes { get; set; }
}

