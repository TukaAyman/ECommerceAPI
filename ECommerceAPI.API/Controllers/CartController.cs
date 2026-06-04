using System.Security.Claims;
using ECommerceAPI.BLL.Interfaces;
using ECommerceAPI.Common.DTOs.Cart;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceAPI.API.Controllers;

[ApiController]
[Route("api/cart")]
[Authorize]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;
    private readonly IValidator<AddToCartDto> _addValidator;
    private readonly IValidator<UpdateCartItemDto> _updateValidator;

    public CartController(ICartService cartService,
        IValidator<AddToCartDto> addValidator,
        IValidator<UpdateCartItemDto> updateValidator)
    {
        _cartService = cartService;
        _addValidator = addValidator;
        _updateValidator = updateValidator;
    }

    private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    /// <summary>Get the current user's cart.</summary>
    [HttpGet]
    public async Task<IActionResult> GetCart()
    {
        var result = await _cartService.GetCartAsync(GetUserId());
        return Ok(result);
    }

    /// <summary>Add an item to the cart.</summary>
    [HttpPost]
    public async Task<IActionResult> AddToCart([FromBody] AddToCartDto dto)
    {
        var validation = await _addValidator.ValidateAsync(dto);
        if (!validation.IsValid)
            return BadRequest(new { IsSuccess = false, Errors = validation.Errors.Select(e => e.ErrorMessage) });

        var result = await _cartService.AddToCartAsync(GetUserId(), dto);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    /// <summary>Update cart item quantity.</summary>
    [HttpPut]
    public async Task<IActionResult> UpdateCartItem([FromBody] UpdateCartItemDto dto)
    {
        var validation = await _updateValidator.ValidateAsync(dto);
        if (!validation.IsValid)
            return BadRequest(new { IsSuccess = false, Errors = validation.Errors.Select(e => e.ErrorMessage) });

        var result = await _cartService.UpdateCartItemAsync(GetUserId(), dto);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    /// <summary>Remove an item from the cart.</summary>
    [HttpDelete("{productId:int}")]
    public async Task<IActionResult> RemoveFromCart(int productId)
    {
        var result = await _cartService.RemoveFromCartAsync(GetUserId(), productId);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
