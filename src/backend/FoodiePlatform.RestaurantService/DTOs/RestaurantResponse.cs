using FoodiePlatform.Shared.Common.Enums;

namespace FoodiePlatform.RestaurantService.DTOs;

public class RestaurantResponse
{
    public Guid Id { get; set; }
    public Guid VendorId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public RestaurantStatus Status { get; set; }
    public decimal Rating { get; set; }
    public int TotalReviews { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<RestaurantHoursResponse> Hours { get; set; } = new();
}

public class RestaurantHoursResponse
{
    public DayOfWeek DayOfWeek { get; set; }
    public TimeOnly? OpenTime { get; set; }
    public TimeOnly? CloseTime { get; set; }
    public bool IsClosed { get; set; }
}

