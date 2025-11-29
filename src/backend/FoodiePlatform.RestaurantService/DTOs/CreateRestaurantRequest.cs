using System.ComponentModel.DataAnnotations;

namespace FoodiePlatform.RestaurantService.DTOs;

public class CreateRestaurantRequest
{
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
}

