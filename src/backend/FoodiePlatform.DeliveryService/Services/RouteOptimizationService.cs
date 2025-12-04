using FoodiePlatform.DeliveryService.Data;
using FoodiePlatform.Shared.Common.Enums;
using Microsoft.EntityFrameworkCore;

namespace FoodiePlatform.DeliveryService.Services;

public class RouteOptimizationService : IRouteOptimizationService
{
    private readonly DeliveryDbContext _context;
    private readonly ILogger<RouteOptimizationService> _logger;

    public RouteOptimizationService(
        DeliveryDbContext context,
        ILogger<RouteOptimizationService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
    {
        const double R = 6371; // Earth's radius in kilometers
        var dLat = ToRadians(lat2 - lat1);
        var dLon = ToRadians(lon2 - lon1);
        
        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        
        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return R * c;
    }

    public int EstimateDuration(double distanceKm, string vehicleType)
    {
        // Average speeds in km/h
        var averageSpeed = vehicleType.ToLower() switch
        {
            "bike" => 15.0,
            "motorcycle" => 40.0,
            "car" => 50.0,
            _ => 30.0 // Default
        };
        
        // Add 5 minutes for pickup time
        var baseMinutes = 5;
        var travelMinutes = (int)Math.Ceiling((distanceKm / averageSpeed) * 60);
        
        return baseMinutes + travelMinutes;
    }

    public async Task<Guid?> FindNearestDriverAsync(
        double latitude,
        double longitude,
        CancellationToken cancellationToken = default)
    {
        var availableDrivers = await _context.Drivers
            .Where(d => d.IsActive && 
                       d.Status == DriverStatus.Available &&
                       d.CurrentLatitude.HasValue &&
                       d.CurrentLongitude.HasValue)
            .ToListAsync(cancellationToken);

        if (!availableDrivers.Any())
        {
            _logger.LogWarning("No available drivers found");
            return null;
        }

        Guid? nearestDriverId = null;
        double minDistance = double.MaxValue;

        foreach (var driver in availableDrivers)
        {
            if (!driver.CurrentLatitude.HasValue || !driver.CurrentLongitude.HasValue)
                continue;

            var distance = CalculateDistance(
                latitude,
                longitude,
                driver.CurrentLatitude.Value,
                driver.CurrentLongitude.Value);

            if (distance < minDistance)
            {
                minDistance = distance;
                nearestDriverId = driver.Id;
            }
        }

        return nearestDriverId;
    }

    private static double ToRadians(double degrees)
    {
        return degrees * Math.PI / 180.0;
    }
}

