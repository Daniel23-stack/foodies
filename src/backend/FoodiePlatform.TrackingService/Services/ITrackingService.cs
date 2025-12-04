using FoodiePlatform.TrackingService.Models;

namespace FoodiePlatform.TrackingService.Services;

public interface ITrackingService
{
    Task SaveLocationUpdateAsync(LocationUpdate locationUpdate);
    Task<List<LocationUpdate>> GetLocationHistoryAsync(Guid driverId, DateTime? startTime = null, DateTime? endTime = null);
    Task<LocationUpdate?> GetLatestLocationAsync(Guid driverId);
    Task<List<LocationUpdate>> GetDeliveryLocationHistoryAsync(Guid deliveryId);
}

