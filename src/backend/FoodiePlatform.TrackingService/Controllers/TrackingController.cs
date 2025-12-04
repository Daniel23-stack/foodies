using FoodiePlatform.Shared.Common.DTOs;
using FoodiePlatform.Shared.Messaging.Events;
using FoodiePlatform.TrackingService.DTOs;
using FoodiePlatform.TrackingService.Hubs;
using FoodiePlatform.TrackingService.Models;
using FoodiePlatform.TrackingService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace FoodiePlatform.TrackingService.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TrackingController : ControllerBase
{
    private readonly ITrackingService _trackingService;
    private readonly IHubContext<TrackingHub> _hubContext;
    private readonly ILogger<TrackingController> _logger;

    public TrackingController(
        ITrackingService trackingService,
        IHubContext<TrackingHub> hubContext,
        ILogger<TrackingController> logger)
    {
        _trackingService = trackingService;
        _hubContext = hubContext;
        _logger = logger;
    }

    [HttpPost("location")]
    [Authorize(Roles = "Driver,Admin")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateLocation(
        [FromBody] UpdateLocationRequest request)
    {
        var driverId = Guid.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? Guid.Empty.ToString());

        var locationUpdate = new LocationUpdate
        {
            DriverId = driverId,
            DeliveryId = request.DeliveryId,
            OrderId = request.OrderId,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            Speed = request.Speed,
            Heading = request.Heading,
            Timestamp = DateTime.UtcNow
        };

        await _trackingService.SaveLocationUpdateAsync(locationUpdate);

        // Broadcast to SignalR clients
        if (request.OrderId.HasValue)
        {
            await _hubContext.Clients.Group($"order_{request.OrderId.Value}")
                .SendAsync("LocationUpdated", new
                {
                    driverId = locationUpdate.DriverId,
                    latitude = locationUpdate.Latitude,
                    longitude = locationUpdate.Longitude,
                    timestamp = locationUpdate.Timestamp,
                    speed = locationUpdate.Speed,
                    heading = locationUpdate.Heading
                });
        }

        // Also broadcast to delivery group if deliveryId is provided
        if (request.DeliveryId.HasValue)
        {
            await _hubContext.Clients.Group($"delivery_{request.DeliveryId.Value}")
                .SendAsync("LocationUpdated", new
                {
                    driverId = locationUpdate.DriverId,
                    latitude = locationUpdate.Latitude,
                    longitude = locationUpdate.Longitude,
                    timestamp = locationUpdate.Timestamp,
                    speed = locationUpdate.Speed,
                    heading = locationUpdate.Heading
                });
        }

        // Publish RabbitMQ event (if needed by other services)
        // This would require RabbitMQ service injection

        return Ok(ApiResponse<object>.SuccessResponse(new { message = "Location updated" }));
    }

    [HttpGet("driver/{driverId}/latest")]
    public async Task<ActionResult<ApiResponse<LocationUpdateResponse>>> GetLatestLocation(Guid driverId)
    {
        // Authorization check
        var userId = Guid.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? Guid.Empty.ToString());
        var userType = User.FindFirst("UserType")?.Value;

        if (userType != "Admin" && userId != driverId)
        {
            return Forbid();
        }

        var location = await _trackingService.GetLatestLocationAsync(driverId);
        if (location == null)
        {
            return NotFound(ApiResponse<LocationUpdateResponse>.ErrorResponse("Location not found"));
        }

        return Ok(ApiResponse<LocationUpdateResponse>.SuccessResponse(MapToResponse(location)));
    }

    [HttpGet("driver/{driverId}/history")]
    public async Task<ActionResult<ApiResponse<List<LocationUpdateResponse>>>> GetLocationHistory(
        Guid driverId,
        [FromQuery] DateTime? startTime,
        [FromQuery] DateTime? endTime)
    {
        // Authorization check
        var userId = Guid.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? Guid.Empty.ToString());
        var userType = User.FindFirst("UserType")?.Value;

        if (userType != "Admin" && userId != driverId)
        {
            return Forbid();
        }

        var locations = await _trackingService.GetLocationHistoryAsync(driverId, startTime, endTime);
        var response = locations.Select(MapToResponse).ToList();

        return Ok(ApiResponse<List<LocationUpdateResponse>>.SuccessResponse(response));
    }

    [HttpGet("delivery/{deliveryId}/history")]
    public async Task<ActionResult<ApiResponse<List<LocationUpdateResponse>>>> GetDeliveryLocationHistory(Guid deliveryId)
    {
        var locations = await _trackingService.GetDeliveryLocationHistoryAsync(deliveryId);
        var response = locations.Select(MapToResponse).ToList();

        return Ok(ApiResponse<List<LocationUpdateResponse>>.SuccessResponse(response));
    }

    private LocationUpdateResponse MapToResponse(LocationUpdate location)
    {
        return new LocationUpdateResponse
        {
            Id = location.Id,
            DriverId = location.DriverId,
            DeliveryId = location.DeliveryId,
            OrderId = location.OrderId,
            Latitude = location.Latitude,
            Longitude = location.Longitude,
            Timestamp = location.Timestamp,
            Speed = location.Speed,
            Heading = location.Heading
        };
    }
}

