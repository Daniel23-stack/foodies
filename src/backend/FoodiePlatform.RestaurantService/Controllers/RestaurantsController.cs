using FoodiePlatform.RestaurantService.Data;
using FoodiePlatform.RestaurantService.DTOs;
using FoodiePlatform.RestaurantService.Models;
using FoodiePlatform.RestaurantService.Services;
using FoodiePlatform.Shared.Common.DTOs;
using FoodiePlatform.Shared.Common.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodiePlatform.RestaurantService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RestaurantsController : ControllerBase
{
    private readonly RestaurantDbContext _context;
    private readonly IMenuService _menuService;
    private readonly IRabbitMQService _rabbitMQService;
    private readonly ILogger<RestaurantsController> _logger;

    public RestaurantsController(
        RestaurantDbContext context,
        IMenuService menuService,
        IRabbitMQService rabbitMQService,
        ILogger<RestaurantsController> logger)
    {
        _context = context;
        _menuService = menuService;
        _rabbitMQService = rabbitMQService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<RestaurantResponse>>>> GetRestaurants(
        [FromQuery] double? latitude,
        [FromQuery] double? longitude,
        [FromQuery] double? radiusKm = 10)
    {
        var query = _context.Restaurants
            .Where(r => r.Status == RestaurantStatus.Active)
            .Include(r => r.Hours)
            .AsQueryable();

        // Filter by location if provided
        if (latitude.HasValue && longitude.HasValue)
        {
            // Simple distance calculation (Haversine formula would be better for production)
            query = query.Where(r =>
                Math.Abs(r.Latitude - latitude.Value) < radiusKm / 111.0 &&
                Math.Abs(r.Longitude - longitude.Value) < radiusKm / 111.0);
        }

        var restaurants = await query.ToListAsync();
        var response = restaurants.Select(MapToResponse).ToList();

        return Ok(ApiResponse<List<RestaurantResponse>>.SuccessResponse(response));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<RestaurantResponse>>> GetRestaurant(Guid id)
    {
        var restaurant = await _context.Restaurants
            .Include(r => r.Hours)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (restaurant == null)
        {
            return NotFound(ApiResponse<RestaurantResponse>.ErrorResponse("Restaurant not found"));
        }

        return Ok(ApiResponse<RestaurantResponse>.SuccessResponse(MapToResponse(restaurant)));
    }

    [HttpPost]
    [Authorize(Roles = "Vendor,Admin")]
    public async Task<ActionResult<ApiResponse<RestaurantResponse>>> CreateRestaurant(
        [FromBody] CreateRestaurantRequest request)
    {
        var vendorId = Guid.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? Guid.Empty.ToString());

        var restaurant = new Restaurant
        {
            VendorId = vendorId,
            Name = request.Name,
            Address = request.Address,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            Status = RestaurantStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        _context.Restaurants.Add(restaurant);
        await _context.SaveChangesAsync();

        _rabbitMQService.PublishRestaurantCreated(restaurant.Id, vendorId, restaurant.Name);

        return CreatedAtAction(
            nameof(GetRestaurant),
            new { id = restaurant.Id },
            ApiResponse<RestaurantResponse>.SuccessResponse(MapToResponse(restaurant), "Restaurant created successfully"));
    }

    [HttpPut("{id}/approve")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<RestaurantResponse>>> ApproveRestaurant(Guid id)
    {
        var restaurant = await _context.Restaurants.FindAsync(id);
        if (restaurant == null)
        {
            return NotFound(ApiResponse<RestaurantResponse>.ErrorResponse("Restaurant not found"));
        }

        restaurant.Status = RestaurantStatus.Active;
        restaurant.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        _rabbitMQService.PublishRestaurantStatusChanged(restaurant.Id, restaurant.Status);

        return Ok(ApiResponse<RestaurantResponse>.SuccessResponse(MapToResponse(restaurant), "Restaurant approved"));
    }

    [HttpGet("{id}/menu")]
    public async Task<ActionResult<ApiResponse<MenuDocument>>> GetMenu(Guid id, [FromQuery] string? lang = null)
    {
        var menu = await _menuService.GetMenuAsync(id, lang);
        if (menu == null)
        {
            return NotFound(ApiResponse<MenuDocument>.ErrorResponse("Menu not found"));
        }

        return Ok(ApiResponse<MenuDocument>.SuccessResponse(menu));
    }

    [HttpPost("{id}/menu")]
    [Authorize(Roles = "Vendor,Admin")]
    public async Task<ActionResult<ApiResponse<MenuDocument>>> CreateMenu(
        Guid id,
        [FromBody] MenuDocument menu)
    {
        // Verify restaurant belongs to vendor
        var restaurant = await _context.Restaurants.FindAsync(id);
        if (restaurant == null)
        {
            return NotFound(ApiResponse<MenuDocument>.ErrorResponse("Restaurant not found"));
        }

        var vendorId = Guid.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? Guid.Empty.ToString());
        if (restaurant.VendorId != vendorId && !User.IsInRole("Admin"))
        {
            return Forbid();
        }

        await _menuService.CreateMenuAsync(id, menu);
        _rabbitMQService.PublishMenuUpdated(id);

        return Ok(ApiResponse<MenuDocument>.SuccessResponse(menu, "Menu created successfully"));
    }

    private RestaurantResponse MapToResponse(Restaurant restaurant)
    {
        return new RestaurantResponse
        {
            Id = restaurant.Id,
            VendorId = restaurant.VendorId,
            Name = restaurant.Name,
            Address = restaurant.Address,
            Latitude = restaurant.Latitude,
            Longitude = restaurant.Longitude,
            Status = restaurant.Status,
            Rating = restaurant.Rating,
            TotalReviews = restaurant.TotalReviews,
            CreatedAt = restaurant.CreatedAt,
            Hours = restaurant.Hours.Select(h => new RestaurantHoursResponse
            {
                DayOfWeek = h.DayOfWeek,
                OpenTime = h.OpenTime,
                CloseTime = h.CloseTime,
                IsClosed = h.IsClosed
            }).ToList()
        };
    }
}

