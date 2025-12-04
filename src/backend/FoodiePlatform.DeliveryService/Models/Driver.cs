using FoodiePlatform.Shared.Common.Enums;
using System.ComponentModel.DataAnnotations;

namespace FoodiePlatform.DeliveryService.Models;

public class Driver
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    
    [Required]
    public Guid UserId { get; set; } // Links to Identity Service user
    
    [Required]
    [MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(100)]
    public string LastName { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(20)]
    public string PhoneNumber { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(50)]
    public string VehicleType { get; set; } = string.Empty; // e.g., "Bike", "Car", "Motorcycle"
    
    [MaxLength(20)]
    public string? LicensePlate { get; set; }
    
    public DriverStatus Status { get; set; } = DriverStatus.Offline;
    
    public double? CurrentLatitude { get; set; }
    
    public double? CurrentLongitude { get; set; }
    
    public DateTime? LastLocationUpdate { get; set; }
    
    public bool IsActive { get; set; } = true;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime? UpdatedAt { get; set; }
    
    // Navigation properties
    public virtual ICollection<Delivery> Deliveries { get; set; } = new List<Delivery>();
}

