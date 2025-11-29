using System.ComponentModel.DataAnnotations;

namespace FoodiePlatform.RestaurantService.Models;

public class RestaurantHours
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    
    [Required]
    public Guid RestaurantId { get; set; }
    
    [Required]
    public DayOfWeek DayOfWeek { get; set; }
    
    public TimeOnly? OpenTime { get; set; }
    
    public TimeOnly? CloseTime { get; set; }
    
    public bool IsClosed { get; set; } = false;
    
    // Navigation property
    public virtual Restaurant? Restaurant { get; set; }
}

