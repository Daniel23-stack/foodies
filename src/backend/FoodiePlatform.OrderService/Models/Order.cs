using FoodiePlatform.Shared.Common.Enums;
using System.ComponentModel.DataAnnotations;

namespace FoodiePlatform.OrderService.Models;

public class Order
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    
    [Required]
    public Guid CustomerId { get; set; }
    
    [Required]
    public Guid RestaurantId { get; set; }
    
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    
    [Required]
    public decimal TotalAmount { get; set; }
    
    [Required]
    [MaxLength(500)]
    public string DeliveryAddress { get; set; } = string.Empty;
    
    public double? DeliveryLatitude { get; set; }
    
    public double? DeliveryLongitude { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime? UpdatedAt { get; set; }
    
    public Guid? DriverId { get; set; }
    
    // Navigation properties
    public virtual ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}

