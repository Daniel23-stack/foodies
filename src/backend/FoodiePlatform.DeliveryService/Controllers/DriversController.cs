using FoodiePlatform.DeliveryService.Data;
using FoodiePlatform.DeliveryService.DTOs;
using FoodiePlatform.DeliveryService.Models;
using FoodiePlatform.DeliveryService.Services;
using FoodiePlatform.Shared.Common.DTOs;
using FoodiePlatform.Shared.Common.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodiePlatform.DeliveryService.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DriversController : ControllerBase
{
    private readonly DeliveryDbContext _context;
    private readonly ILogger<DriversController> _logger;

    public DriversController(
        DeliveryDbContext context,
        ILogger<DriversController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<List<DriverResponse>>>> GetDrivers()
    {
        var drivers = await _context.Drivers
            .OrderBy(d => d.CreatedAt)
            .ToListAsync();

        var response = drivers.Select(MapToResponse).ToList();
        return Ok(ApiResponse<List<DriverResponse>>.SuccessResponse(response));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<DriverResponse>>> GetDriver(Guid id)
    {
        var driver = await _context.Drivers.FindAsync(id);
        if (driver == null)
        {
            return NotFound(ApiResponse<DriverResponse>.ErrorResponse("Driver not found"));
        }

        // Authorization: Drivers can only view their own profile unless Admin
        var userId = Guid.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? Guid.Empty.ToString());
        if (!User.IsInRole("Admin") && driver.UserId != userId)
        {
            return Forbid();
        }

        return Ok(ApiResponse<DriverResponse>.SuccessResponse(MapToResponse(driver)));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<DriverResponse>>> CreateDriver([FromBody] CreateDriverRequest request)
    {
        // Check if driver already exists for this user
        var existingDriver = await _context.Drivers
            .FirstOrDefaultAsync(d => d.UserId == request.UserId);

        if (existingDriver != null)
        {
            return BadRequest(ApiResponse<DriverResponse>.ErrorResponse("Driver already exists for this user"));
        }

        var driver = new Driver
        {
            UserId = request.UserId,
            FirstName = request.FirstName,
            LastName = request.LastName,
            PhoneNumber = request.PhoneNumber,
            VehicleType = request.VehicleType,
            LicensePlate = request.LicensePlate,
            Status = DriverStatus.Offline,
            CreatedAt = DateTime.UtcNow
        };

        _context.Drivers.Add(driver);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetDriver),
            new { id = driver.Id },
            ApiResponse<DriverResponse>.SuccessResponse(MapToResponse(driver), "Driver created successfully"));
    }

    [HttpPut("{id}/status")]
    [Authorize(Roles = "Driver,Admin")]
    public async Task<ActionResult<ApiResponse<DriverResponse>>> UpdateDriverStatus(
        Guid id,
        [FromBody] DriverStatus status)
    {
        var driver = await _context.Drivers.FindAsync(id);
        if (driver == null)
        {
            return NotFound(ApiResponse<DriverResponse>.ErrorResponse("Driver not found"));
        }

        // Authorization check
        var userId = Guid.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? Guid.Empty.ToString());
        if (!User.IsInRole("Admin") && driver.UserId != userId)
        {
            return Forbid();
        }

        driver.Status = status;
        driver.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return Ok(ApiResponse<DriverResponse>.SuccessResponse(MapToResponse(driver), "Driver status updated"));
    }

    [HttpPut("{id}/location")]
    [Authorize(Roles = "Driver,Admin")]
    public async Task<ActionResult<ApiResponse<DriverResponse>>> UpdateDriverLocation(
        Guid id,
        [FromBody] UpdateDriverLocationRequest request)
    {
        var driver = await _context.Drivers.FindAsync(id);
        if (driver == null)
        {
            return NotFound(ApiResponse<DriverResponse>.ErrorResponse("Driver not found"));
        }

        // Authorization check
        var userId = Guid.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? Guid.Empty.ToString());
        if (!User.IsInRole("Admin") && driver.UserId != userId)
        {
            return Forbid();
        }

        driver.CurrentLatitude = request.Latitude;
        driver.CurrentLongitude = request.Longitude;
        driver.LastLocationUpdate = DateTime.UtcNow;
        driver.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return Ok(ApiResponse<DriverResponse>.SuccessResponse(MapToResponse(driver), "Driver location updated"));
    }

    private DriverResponse MapToResponse(Driver driver)
    {
        return new DriverResponse
        {
            Id = driver.Id,
            UserId = driver.UserId,
            FirstName = driver.FirstName,
            LastName = driver.LastName,
            PhoneNumber = driver.PhoneNumber,
            VehicleType = driver.VehicleType,
            LicensePlate = driver.LicensePlate,
            Status = driver.Status,
            CurrentLatitude = driver.CurrentLatitude,
            CurrentLongitude = driver.CurrentLongitude,
            LastLocationUpdate = driver.LastLocationUpdate,
            IsActive = driver.IsActive,
            CreatedAt = driver.CreatedAt
        };
    }
}

