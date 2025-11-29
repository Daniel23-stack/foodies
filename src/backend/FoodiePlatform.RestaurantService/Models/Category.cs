using System.ComponentModel.DataAnnotations;

namespace FoodiePlatform.RestaurantService.Models;

public class Category
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [MaxLength(500)]
    public string? IconUrl { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

