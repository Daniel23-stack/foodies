using FoodiePlatform.Shared.Common.Enums;

namespace FoodiePlatform.DeliveryService.DTOs;

public class DriverResponse
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string VehicleType { get; set; } = string.Empty;
    public string? LicensePlate { get; set; }
    public DriverStatus Status { get; set; }
    public double? CurrentLatitude { get; set; }
    public double? CurrentLongitude { get; set; }
    public DateTime? LastLocationUpdate { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

