using System.ComponentModel.DataAnnotations;

namespace FoodiePlatform.DeliveryService.DTOs;

public class AssignDeliveryRequest
{
    [Required]
    public Guid OrderId { get; set; }
    
    [Required]
    public Guid RestaurantId { get; set; }
    
    [Required]
    public Guid CustomerId { get; set; }
    
    [Required]
    [MaxLength(500)]
    public string DeliveryAddress { get; set; } = string.Empty;
    
    public double? DeliveryLatitude { get; set; }
    
    public double? DeliveryLongitude { get; set; }
    
    public double? RestaurantLatitude { get; set; }
    
    public double? RestaurantLongitude { get; set; }
    
    public Guid? DriverId { get; set; } // Optional: if not provided, auto-assign
}

