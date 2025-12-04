namespace FoodiePlatform.DeliveryService.Services;

public interface IRouteOptimizationService
{
    /// <summary>
    /// Calculates the distance between two points using Haversine formula
    /// </summary>
    double CalculateDistance(double lat1, double lon1, double lat2, double lon2);
    
    /// <summary>
    /// Estimates delivery duration in minutes based on distance
    /// </summary>
    int EstimateDuration(double distanceKm, string vehicleType);
    
    /// <summary>
    /// Finds the nearest available driver to a location
    /// </summary>
    Task<Guid?> FindNearestDriverAsync(
        double latitude,
        double longitude,
        CancellationToken cancellationToken = default);
}

