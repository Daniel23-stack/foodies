using FoodiePlatform.Shared.Common.Enums;

namespace FoodiePlatform.DeliveryService.DTOs;

public class DeliveryResponse
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public Guid DriverId { get; set; }
    public Guid RestaurantId { get; set; }
    public Guid CustomerId { get; set; }
    public string DeliveryAddress { get; set; } = string.Empty;
    public double? DeliveryLatitude { get; set; }
    public double? DeliveryLongitude { get; set; }
    public double? RestaurantLatitude { get; set; }
    public double? RestaurantLongitude { get; set; }
    public DeliveryStatus Status { get; set; }
    public DateTime AssignedAt { get; set; }
    public DateTime? PickedUpAt { get; set; }
    public DateTime? DeliveredAt { get; set; }
    public DateTime? CancelledAt { get; set; }
    public string? CancellationReason { get; set; }
    public decimal EstimatedDistanceKm { get; set; }
    public int EstimatedDurationMinutes { get; set; }
    public DriverResponse? Driver { get; set; }
}

