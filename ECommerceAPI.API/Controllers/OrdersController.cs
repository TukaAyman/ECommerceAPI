using System.Security.Claims;
using ECommerceAPI.BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceAPI.API.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    /// <summary>Place an order from the current cart.</summary>
    [HttpPost]
    public async Task<IActionResult> PlaceOrder()
    {
        var result = await _orderService.PlaceOrderAsync(GetUserId());
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    /// <summary>Get order history for the authenticated user.</summary>
    [HttpGet]
    public async Task<IActionResult> GetOrderHistory()
    {
        var result = await _orderService.GetOrderHistoryAsync(GetUserId());
        return Ok(result);
    }

    /// <summary>Get order details by ID.</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetOrderById(int id)
    {
        var result = await _orderService.GetOrderByIdAsync(GetUserId(), id);
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }
}
