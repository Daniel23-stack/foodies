using FoodiePlatform.DeliveryService.Data;
using FoodiePlatform.DeliveryService.DTOs;
using FoodiePlatform.DeliveryService.Models;
using FoodiePlatform.DeliveryService.Services;
using FoodiePlatform.Shared.Common.DTOs;
using FoodiePlatform.Shared.Common.Enums;
using FoodiePlatform.Shared.Messaging.Events;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodiePlatform.DeliveryService.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DeliveriesController : ControllerBase
{
    private readonly DeliveryDbContext _context;
    private readonly IRouteOptimizationService _routeOptimizationService;
    private readonly IRabbitMQService _rabbitMQService;
    private readonly ILogger<DeliveriesController> _logger;

    public DeliveriesController(
        DeliveryDbContext context,
        IRouteOptimizationService routeOptimizationService,
        IRabbitMQService rabbitMQService,
        ILogger<DeliveriesController> logger)
    {
        _context = context;
        _routeOptimizationService = routeOptimizationService;
        _rabbitMQService = rabbitMQService;
        _logger = logger;
    }

    [HttpPost("assign")]
    [Authorize(Roles = "Admin,Vendor")]
    public async Task<ActionResult<ApiResponse<DeliveryResponse>>> AssignDelivery(
        [FromBody] AssignDeliveryRequest request)
    {
        // Check if delivery already exists for this order
        var existingDelivery = await _context.Deliveries
            .FirstOrDefaultAsync(d => d.OrderId == request.OrderId);

        if (existingDelivery != null)
        {
            return BadRequest(ApiResponse<DeliveryResponse>.ErrorResponse("Delivery already assigned for this order"));
        }

        Guid driverId;
        Driver? driver = null;

        if (request.DriverId.HasValue)
        {
            // Use specified driver
            driver = await _context.Drivers.FindAsync(request.DriverId.Value);
            if (driver == null || !driver.IsActive || driver.Status != DriverStatus.Available)
            {
                return BadRequest(ApiResponse<DeliveryResponse>.ErrorResponse("Driver not available"));
            }
            driverId = driver.Id;
        }
        else
        {
            // Auto-assign nearest available driver
            if (!request.DeliveryLatitude.HasValue || !request.DeliveryLongitude.HasValue)
            {
                return BadRequest(ApiResponse<DeliveryResponse>.ErrorResponse("Delivery coordinates required for auto-assignment"));
            }

            var nearestDriverId = await _routeOptimizationService.FindNearestDriverAsync(
                request.DeliveryLatitude.Value,
                request.DeliveryLongitude.Value);

            if (!nearestDriverId.HasValue)
            {
                return BadRequest(ApiResponse<DeliveryResponse>.ErrorResponse("No available drivers found"));
            }

            driver = await _context.Drivers.FindAsync(nearestDriverId.Value);
            if (driver == null)
            {
                return BadRequest(ApiResponse<DeliveryResponse>.ErrorResponse("Driver not found"));
            }
            driverId = driver.Id;
        }

        // Calculate distance and estimated duration
        double distanceKm = 0;
        int estimatedMinutes = 0;

        if (request.RestaurantLatitude.HasValue && request.RestaurantLongitude.HasValue &&
            request.DeliveryLatitude.HasValue && request.DeliveryLongitude.HasValue)
        {
            distanceKm = (decimal)_routeOptimizationService.CalculateDistance(
                request.RestaurantLatitude.Value,
                request.RestaurantLongitude.Value,
                request.DeliveryLatitude.Value,
                request.DeliveryLongitude.Value);
            
            estimatedMinutes = _routeOptimizationService.EstimateDuration(
                (double)distanceKm,
                driver.VehicleType);
        }

        var delivery = new Delivery
        {
            OrderId = request.OrderId,
            DriverId = driverId,
            RestaurantId = request.RestaurantId,
            CustomerId = request.CustomerId,
            DeliveryAddress = request.DeliveryAddress,
            DeliveryLatitude = request.DeliveryLatitude,
            DeliveryLongitude = request.DeliveryLongitude,
            RestaurantLatitude = request.RestaurantLatitude,
            RestaurantLongitude = request.RestaurantLongitude,
            Status = DeliveryStatus.Assigned,
            EstimatedDistanceKm = (decimal)distanceKm,
            EstimatedDurationMinutes = estimatedMinutes,
            AssignedAt = DateTime.UtcNow
        };

        // Update driver status
        driver.Status = DriverStatus.OnDelivery;
        driver.UpdatedAt = DateTime.UtcNow;

        _context.Deliveries.Add(delivery);
        await _context.SaveChangesAsync();

        // Publish event
        _rabbitMQService.PublishDeliveryAssigned(new DeliveryAssignedEvent
        {
            DeliveryId = delivery.Id,
            OrderId = delivery.OrderId,
            DriverId = delivery.DriverId,
            AssignedAt = delivery.AssignedAt
        });

        return CreatedAtAction(
            nameof(GetDelivery),
            new { id = delivery.Id },
            ApiResponse<DeliveryResponse>.SuccessResponse(MapToResponse(delivery), "Delivery assigned successfully"));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<DeliveryResponse>>> GetDelivery(Guid id)
    {
        var delivery = await _context.Deliveries
            .Include(d => d.Driver)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (delivery == null)
        {
            return NotFound(ApiResponse<DeliveryResponse>.ErrorResponse("Delivery not found"));
        }

        // Authorization check
        var userId = Guid.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? Guid.Empty.ToString());
        var userType = User.FindFirst("UserType")?.Value;

        if (userType != "Admin" &&
            delivery.CustomerId != userId &&
            delivery.Driver?.UserId != userId)
        {
            return Forbid();
        }

        return Ok(ApiResponse<DeliveryResponse>.SuccessResponse(MapToResponse(delivery)));
    }

    [HttpGet("order/{orderId}")]
    public async Task<ActionResult<ApiResponse<DeliveryResponse>>> GetDeliveryByOrderId(Guid orderId)
    {
        var delivery = await _context.Deliveries
            .Include(d => d.Driver)
            .FirstOrDefaultAsync(d => d.OrderId == orderId);

        if (delivery == null)
        {
            return NotFound(ApiResponse<DeliveryResponse>.ErrorResponse("Delivery not found"));
        }

        // Authorization check
        var userId = Guid.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? Guid.Empty.ToString());
        var userType = User.FindFirst("UserType")?.Value;

        if (userType != "Admin" &&
            delivery.CustomerId != userId &&
            delivery.Driver?.UserId != userId)
        {
            return Forbid();
        }

        return Ok(ApiResponse<DeliveryResponse>.SuccessResponse(MapToResponse(delivery)));
    }

    [HttpPut("{id}/status")]
    [Authorize(Roles = "Driver,Admin")]
    public async Task<ActionResult<ApiResponse<DeliveryResponse>>> UpdateDeliveryStatus(
        Guid id,
        [FromBody] DeliveryStatus status)
    {
        var delivery = await _context.Deliveries
            .Include(d => d.Driver)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (delivery == null)
        {
            return NotFound(ApiResponse<DeliveryResponse>.ErrorResponse("Delivery not found"));
        }

        // Authorization check
        var userId = Guid.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? Guid.Empty.ToString());
        if (!User.IsInRole("Admin") && delivery.Driver?.UserId != userId)
        {
            return Forbid();
        }

        var oldStatus = delivery.Status;
        delivery.Status = status;
        delivery.UpdatedAt = DateTime.UtcNow;

        switch (status)
        {
            case DeliveryStatus.PickedUp:
                delivery.PickedUpAt = DateTime.UtcNow;
                break;
            case DeliveryStatus.Delivered:
                delivery.DeliveredAt = DateTime.UtcNow;
                if (delivery.Driver != null)
                {
                    delivery.Driver.Status = DriverStatus.Available;
                    delivery.Driver.UpdatedAt = DateTime.UtcNow;
                }
                _rabbitMQService.PublishDeliveryCompleted(new DeliveryCompletedEvent
                {
                    DeliveryId = delivery.Id,
                    OrderId = delivery.OrderId,
                    DriverId = delivery.DriverId,
                    CompletedAt = delivery.DeliveredAt.Value
                });
                break;
            case DeliveryStatus.Cancelled:
                delivery.CancelledAt = DateTime.UtcNow;
                if (delivery.Driver != null)
                {
                    delivery.Driver.Status = DriverStatus.Available;
                    delivery.Driver.UpdatedAt = DateTime.UtcNow;
                }
                break;
        }

        await _context.SaveChangesAsync();

        return Ok(ApiResponse<DeliveryResponse>.SuccessResponse(MapToResponse(delivery), "Delivery status updated"));
    }

    private DeliveryResponse MapToResponse(Delivery delivery)
    {
        return new DeliveryResponse
        {
            Id = delivery.Id,
            OrderId = delivery.OrderId,
            DriverId = delivery.DriverId,
            RestaurantId = delivery.RestaurantId,
            CustomerId = delivery.CustomerId,
            DeliveryAddress = delivery.DeliveryAddress,
            DeliveryLatitude = delivery.DeliveryLatitude,
            DeliveryLongitude = delivery.DeliveryLongitude,
            RestaurantLatitude = delivery.RestaurantLatitude,
            RestaurantLongitude = delivery.RestaurantLongitude,
            Status = delivery.Status,
            AssignedAt = delivery.AssignedAt,
            PickedUpAt = delivery.PickedUpAt,
            DeliveredAt = delivery.DeliveredAt,
            CancelledAt = delivery.CancelledAt,
            CancellationReason = delivery.CancellationReason,
            EstimatedDistanceKm = delivery.EstimatedDistanceKm,
            EstimatedDurationMinutes = delivery.EstimatedDurationMinutes,
            Driver = delivery.Driver != null ? new DriverResponse
            {
                Id = delivery.Driver.Id,
                UserId = delivery.Driver.UserId,
                FirstName = delivery.Driver.FirstName,
                LastName = delivery.Driver.LastName,
                PhoneNumber = delivery.Driver.PhoneNumber,
                VehicleType = delivery.Driver.VehicleType,
                LicensePlate = delivery.Driver.LicensePlate,
                Status = delivery.Driver.Status,
                CurrentLatitude = delivery.Driver.CurrentLatitude,
                CurrentLongitude = delivery.Driver.CurrentLongitude,
                LastLocationUpdate = delivery.Driver.LastLocationUpdate,
                IsActive = delivery.Driver.IsActive,
                CreatedAt = delivery.Driver.CreatedAt
            } : null
        };
    }
}

