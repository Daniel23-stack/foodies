using System.ComponentModel.DataAnnotations;

namespace FoodiePlatform.OrderService.DTOs;

public class CreateOrderRequest
{
    [Required]
    public Guid RestaurantId { get; set; }
    
    [Required]
    [MinLength(1)]
    public List<OrderItemRequest> Items { get; set; } = new();
    
    [Required]
    [MaxLength(500)]
    public string DeliveryAddress { get; set; } = string.Empty;
    
    public double? DeliveryLatitude { get; set; }
    
    public double? DeliveryLongitude { get; set; }
}

public class OrderItemRequest
{
    [Required]
    public Guid MenuItemId { get; set; }
    
    [Required]
    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
    
    [Required]
    [Range(0.01, double.MaxValue)]
    public decimal Price { get; set; }
}

