using FoodiePlatform.Shared.Common.Enums;
using System.ComponentModel.DataAnnotations;

namespace FoodiePlatform.DeliveryService.Models;

public class Delivery
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    
    [Required]
    public Guid OrderId { get; set; }
    
    [Required]
    public Guid DriverId { get; set; }
    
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
    
    public DeliveryStatus Status { get; set; } = DeliveryStatus.Assigned;
    
    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime? PickedUpAt { get; set; }
    
    public DateTime? DeliveredAt { get; set; }
    
    public DateTime? CancelledAt { get; set; }
    
    [MaxLength(500)]
    public string? CancellationReason { get; set; }
    
    public decimal EstimatedDistanceKm { get; set; }
    
    public int EstimatedDurationMinutes { get; set; }
    
    // Navigation properties
    public virtual Driver Driver { get; set; } = null!;
}

