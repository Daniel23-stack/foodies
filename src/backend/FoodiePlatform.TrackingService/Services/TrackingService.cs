using FoodiePlatform.TrackingService.Models;
using MongoDB.Driver;

namespace FoodiePlatform.TrackingService.Services;

public class TrackingService : ITrackingService
{
    private readonly IMongoCollection<LocationUpdate> _locations;
    private readonly ILogger<TrackingService> _logger;

    public TrackingService(IMongoDatabase mongoDatabase, ILogger<TrackingService> logger)
    {
        _locations = mongoDatabase.GetCollection<LocationUpdate>("location_updates");
        _logger = logger;
        
        // Create indexes
        var indexBuilder = Builders<LocationUpdate>.IndexKeys;
        _locations.Indexes.CreateOne(
            new CreateIndexModel<LocationUpdate>(
                indexBuilder.Ascending(l => l.DriverId).Ascending(l => l.Timestamp)));
        _locations.Indexes.CreateOne(
            new CreateIndexModel<LocationUpdate>(
                indexBuilder.Ascending(l => l.DeliveryId).Ascending(l => l.Timestamp)));
        _locations.Indexes.CreateOne(
            new CreateIndexModel<LocationUpdate>(
                indexBuilder.Ascending(l => l.OrderId).Ascending(l => l.Timestamp)));
    }

    public async Task SaveLocationUpdateAsync(LocationUpdate locationUpdate)
    {
        await _locations.InsertOneAsync(locationUpdate);
        _logger.LogInformation(
            "Saved location update for driver {DriverId} at ({Lat}, {Lon})",
            locationUpdate.DriverId,
            locationUpdate.Latitude,
            locationUpdate.Longitude);
    }

    public async Task<List<LocationUpdate>> GetLocationHistoryAsync(
        Guid driverId,
        DateTime? startTime = null,
        DateTime? endTime = null)
    {
        var filter = Builders<LocationUpdate>.Filter.Eq(l => l.DriverId, driverId);
        
        if (startTime.HasValue)
        {
            filter &= Builders<LocationUpdate>.Filter.Gte(l => l.Timestamp, startTime.Value);
        }
        
        if (endTime.HasValue)
        {
            filter &= Builders<LocationUpdate>.Filter.Lte(l => l.Timestamp, endTime.Value);
        }

        return await _locations
            .Find(filter)
            .SortByDescending(l => l.Timestamp)
            .Limit(1000) // Limit to prevent excessive data
            .ToListAsync();
    }

    public async Task<LocationUpdate?> GetLatestLocationAsync(Guid driverId)
    {
        return await _locations
            .Find(l => l.DriverId == driverId)
            .SortByDescending(l => l.Timestamp)
            .FirstOrDefaultAsync();
    }

    public async Task<List<LocationUpdate>> GetDeliveryLocationHistoryAsync(Guid deliveryId)
    {
        return await _locations
            .Find(l => l.DeliveryId == deliveryId)
            .SortBy(l => l.Timestamp)
            .ToListAsync();
    }
}

