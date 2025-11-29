using FoodiePlatform.Shared.Common.Enums;
using System.ComponentModel.DataAnnotations;

namespace FoodiePlatform.RestaurantService.Models;

public class Restaurant
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    
    [Required]
    public Guid VendorId { get; set; }
    
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(500)]
    public string Address { get; set; } = string.Empty;
    
    [Required]
    public double Latitude { get; set; }
    
    [Required]
    public double Longitude { get; set; }
    
    public RestaurantStatus Status { get; set; } = RestaurantStatus.Pending;
    
    public decimal Rating { get; set; } = 0;
    
    public int TotalReviews { get; set; } = 0;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime? UpdatedAt { get; set; }
    
    // Navigation properties
    public virtual ICollection<RestaurantHours> Hours { get; set; } = new List<RestaurantHours>();
}

