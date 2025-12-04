using System.ComponentModel.DataAnnotations;

namespace FoodiePlatform.DeliveryService.DTOs;

public class UpdateDriverLocationRequest
{
    [Required]
    [Range(-90, 90)]
    public double Latitude { get; set; }
    
    [Required]
    [Range(-180, 180)]
    public double Longitude { get; set; }
}

