using FoodiePlatform.OrderService.Data;
using FoodiePlatform.OrderService.DTOs;
using FoodiePlatform.OrderService.Models;
using FoodiePlatform.OrderService.Services;
using FoodiePlatform.Shared.Common.DTOs;
using FoodiePlatform.Shared.Common.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodiePlatform.OrderService.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly OrderDbContext _context;
    private readonly IRabbitMQService _rabbitMQService;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(
        OrderDbContext context,
        IRabbitMQService rabbitMQService,
        ILogger<OrdersController> logger)
    {
        _context = context;
        _rabbitMQService = rabbitMQService;
        _logger = logger;
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<OrderResponse>>> CreateOrder([FromBody] CreateOrderRequest request)
    {
        var customerId = Guid.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? Guid.Empty.ToString());

        var order = new Order
        {
            CustomerId = customerId,
            RestaurantId = request.RestaurantId,
            DeliveryAddress = request.DeliveryAddress,
            DeliveryLatitude = request.DeliveryLatitude,
            DeliveryLongitude = request.DeliveryLongitude,
            Status = OrderStatus.Pending,
            TotalAmount = request.Items.Sum(i => i.Price * i.Quantity),
            CreatedAt = DateTime.UtcNow
        };

        foreach (var itemRequest in request.Items)
        {
            var orderItem = new OrderItem
            {
                OrderId = order.Id,
                MenuItemId = itemRequest.MenuItemId,
                ItemName = $"Item {itemRequest.MenuItemId}", // In production, fetch from menu service
                Quantity = itemRequest.Quantity,
                Price = itemRequest.Price
            };
            order.Items.Add(orderItem);
        }

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        _rabbitMQService.PublishOrderCreated(
            order.Id,
            order.CustomerId,
            order.RestaurantId,
            order.TotalAmount,
            order.DeliveryAddress);

        return CreatedAtAction(
            nameof(GetOrder),
            new { id = order.Id },
            ApiResponse<OrderResponse>.SuccessResponse(MapToResponse(order), "Order created successfully"));
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<OrderResponse>>>> GetOrders()
    {
        var userId = Guid.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? Guid.Empty.ToString());
        var userType = User.FindFirst("UserType")?.Value;

        IQueryable<Order> query = _context.Orders.Include(o => o.Items);

        // Filter based on user type
        if (userType == "Customer")
        {
            query = query.Where(o => o.CustomerId == userId);
        }
        else if (userType == "Vendor")
        {
            // In production, join with RestaurantService to filter by vendor's restaurants
            query = query.Where(o => o.RestaurantId != Guid.Empty); // Placeholder
        }
        else if (userType == "Driver")
        {
            query = query.Where(o => o.DriverId == userId || o.DriverId == null);
        }

        var orders = await query.OrderByDescending(o => o.CreatedAt).ToListAsync();
        var response = orders.Select(MapToResponse).ToList();

        return Ok(ApiResponse<List<OrderResponse>>.SuccessResponse(response));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<OrderResponse>>> GetOrder(Guid id)
    {
        var order = await _context.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null)
        {
            return NotFound(ApiResponse<OrderResponse>.ErrorResponse("Order not found"));
        }

        // Authorization check
        var userId = Guid.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? Guid.Empty.ToString());
        var userType = User.FindFirst("UserType")?.Value;

        if (userType != "Admin" && 
            order.CustomerId != userId && 
            order.DriverId != userId)
        {
            return Forbid();
        }

        return Ok(ApiResponse<OrderResponse>.SuccessResponse(MapToResponse(order)));
    }

    [HttpPut("{id}/status")]
    [Authorize(Roles = "Vendor,Driver,Admin")]
    public async Task<ActionResult<ApiResponse<OrderResponse>>> UpdateOrderStatus(
        Guid id,
        [FromBody] UpdateOrderStatusRequest request)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order == null)
        {
            return NotFound(ApiResponse<OrderResponse>.ErrorResponse("Order not found"));
        }

        var oldStatus = order.Status;
        order.Status = request.Status;
        order.UpdatedAt = DateTime.UtcNow;

        if (request.Status == OrderStatus.OutForDelivery && request.DriverId.HasValue)
        {
            order.DriverId = request.DriverId.Value;
        }

        await _context.SaveChangesAsync();

        _rabbitMQService.PublishOrderStatusUpdated(order.Id, order.Status, order.DriverId);

        return Ok(ApiResponse<OrderResponse>.SuccessResponse(MapToResponse(order), "Order status updated"));
    }

    [HttpPut("{id}/cancel")]
    public async Task<ActionResult<ApiResponse<OrderResponse>>> CancelOrder(
        Guid id,
        [FromBody] CancelOrderRequest? request)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order == null)
        {
            return NotFound(ApiResponse<OrderResponse>.ErrorResponse("Order not found"));
        }

        // Only allow cancellation if order is not already delivered or cancelled
        if (order.Status == OrderStatus.Delivered || order.Status == OrderStatus.Cancelled)
        {
            return BadRequest(ApiResponse<OrderResponse>.ErrorResponse("Cannot cancel order in current status"));
        }

        order.Status = OrderStatus.Cancelled;
        order.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        _rabbitMQService.PublishOrderCancelled(
            order.Id,
            order.CustomerId,
            order.RestaurantId,
            request?.Reason ?? "Cancelled by customer");

        return Ok(ApiResponse<OrderResponse>.SuccessResponse(MapToResponse(order), "Order cancelled"));
    }

    private OrderResponse MapToResponse(Order order)
    {
        return new OrderResponse
        {
            Id = order.Id,
            CustomerId = order.CustomerId,
            RestaurantId = order.RestaurantId,
            Status = order.Status,
            TotalAmount = order.TotalAmount,
            DeliveryAddress = order.DeliveryAddress,
            DeliveryLatitude = order.DeliveryLatitude,
            DeliveryLongitude = order.DeliveryLongitude,
            CreatedAt = order.CreatedAt,
            UpdatedAt = order.UpdatedAt,
            DriverId = order.DriverId,
            Items = order.Items.Select(i => new OrderItemResponse
            {
                Id = i.Id,
                MenuItemId = i.MenuItemId,
                ItemName = i.ItemName,
                Quantity = i.Quantity,
                Price = i.Price
            }).ToList()
        };
    }
}

public class UpdateOrderStatusRequest
{
    public OrderStatus Status { get; set; }
    public Guid? DriverId { get; set; }
}

public class CancelOrderRequest
{
    public string? Reason { get; set; }
}

