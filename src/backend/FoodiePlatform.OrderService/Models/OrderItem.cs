using System.ComponentModel.DataAnnotations;

namespace FoodiePlatform.OrderService.Models;

public class OrderItem
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    
    [Required]
    public Guid OrderId { get; set; }
    
    [Required]
    public Guid MenuItemId { get; set; }
    
    [Required]
    [MaxLength(200)]
    public string ItemName { get; set; } = string.Empty;
    
    [Required]
    public int Quantity { get; set; }
    
    [Required]
    public decimal Price { get; set; }
    
    // Navigation property
    public virtual Order? Order { get; set; }
}

