using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderManagement.API.DTOs;
using OrderManagement.API.Services;
using System.Security.Claims;

namespace OrderManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(IOrderService orderService, ILogger<OrdersController> logger)
    {
        _orderService = orderService;
        _logger = logger;
    }

    private string GetCurrentUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier) 
            ?? User.FindFirstValue("sub") 
            ?? "";
    }

    // GET: api/orders
    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrderDto>>> GetAllOrders()
    {
        var orders = await _orderService.GetAllOrdersAsync();
        return Ok(orders);
    }

    // GET: api/orders/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<OrderDto>> GetOrder(Guid id)
    {
        var order = await _orderService.GetOrderByIdAsync(id);
        if (order == null)
            return NotFound();

        return Ok(order);
    }

    // POST: api/orders
    [HttpPost]
    public async Task<ActionResult<OrderDto>> CreateOrder([FromBody] CreateOrderDto createOrderDto)
    {
        var userId = GetCurrentUserId();
        var order = await _orderService.CreateOrderAsync(createOrderDto, userId);
        return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, order);
    }

    // PUT: api/orders/{id}
    [HttpPut("{id}")]
    public async Task<ActionResult<OrderDto>> UpdateOrder(Guid id, [FromBody] UpdateOrderDto updateOrderDto)
    {
        var order = await _orderService.UpdateOrderAsync(id, updateOrderDto);
        if (order == null)
            return NotFound();

        return Ok(order);
    }

    // DELETE: api/orders/{id}
    [HttpDelete("{id}")]
    [Authorize(Roles = "admin,supervisor")]
    public async Task<ActionResult> DeleteOrder(Guid id)
    {
        var result = await _orderService.DeleteOrderAsync(id);
        if (!result)
            return NotFound();

        return NoContent();
    }

    // PUT: api/orders/{id}/assign
    [HttpPut("{id}/assign")]
    [Authorize(Roles = "admin,supervisor")]
    public async Task<ActionResult<OrderDto>> AssignOrder(Guid id, [FromBody] AssignOrderDto assignOrderDto)
    {
        var order = await _orderService.AssignOrderAsync(id, assignOrderDto.AssignedToUserId);
        if (order == null)
            return NotFound();

        return Ok(order);
    }

    // PUT: api/orders/{id}/status
    [HttpPut("{id}/status")]
    [Authorize(Roles = "admin,supervisor,operative")]
    public async Task<ActionResult<OrderDto>> UpdateOrderStatus(Guid id, [FromBody] UpdateOrderStatusDto statusDto)
    {
        var order = await _orderService.UpdateOrderStatusAsync(id, statusDto.Status);
        if (order == null)
            return NotFound();

        return Ok(order);
    }
}
