using System.ComponentModel.DataAnnotations;

namespace FoodiePlatform.TrackingService.DTOs;

public class UpdateLocationRequest
{
    [Required]
    [Range(-90, 90)]
    public double Latitude { get; set; }
    
    [Required]
    [Range(-180, 180)]
    public double Longitude { get; set; }
    
    public Guid? DeliveryId { get; set; }
    
    public Guid? OrderId { get; set; }
    
    [Range(0, 200)]
    public double? Speed { get; set; } // km/h
    
    [Range(0, 360)]
    public double? Heading { get; set; } // degrees
}

