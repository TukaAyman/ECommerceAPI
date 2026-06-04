using AutoMapper;
using ECommerceAPI.BLL.Interfaces;
using ECommerceAPI.Common.DTOs.Cart;
using ECommerceAPI.Common.Entities;
using ECommerceAPI.Common.Results;
using ECommerceAPI.DAL.Repositories.Interfaces;
using Microsoft.Extensions.Logging;

namespace ECommerceAPI.BLL.Services;

public class CartService : ICartService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<CartService> _logger;

    public CartService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<CartService> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<Result<CartDto>> GetCartAsync(string userId)
    {
        var cart = await _unitOfWork.Carts.GetCartByUserIdAsync(userId);
        if (cart == null)
        {
            cart = new Cart { UserId = userId };
            await _unitOfWork.Carts.AddAsync(cart);
            await _unitOfWork.SaveChangesAsync();
            cart = await _unitOfWork.Carts.GetCartByUserIdAsync(userId);
        }
        return Result<CartDto>.Success(_mapper.Map<CartDto>(cart));
    }

    public async Task<Result<CartDto>> AddToCartAsync(string userId, AddToCartDto dto)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(dto.ProductId);
        if (product == null)
            return Result<CartDto>.Failure($"Product with ID {dto.ProductId} not found.");

        if (product.StockQuantity < dto.Quantity)
            return Result<CartDto>.Failure($"Insufficient stock. Available: {product.StockQuantity}.");

        var cart = await _unitOfWork.Carts.GetCartByUserIdAsync(userId);
        if (cart == null)
        {
            cart = new Cart { UserId = userId };
            await _unitOfWork.Carts.AddAsync(cart);
            await _unitOfWork.SaveChangesAsync();
            cart = await _unitOfWork.Carts.GetCartByUserIdAsync(userId);
        }

        var existingItem = await _unitOfWork.Carts.GetCartItemAsync(cart!.Id, dto.ProductId);
        if (existingItem != null)
        {
            existingItem.Quantity += dto.Quantity;
        }
        else
        {
            cart.CartItems.Add(new CartItem
            {
                CartId = cart.Id,
                ProductId = dto.ProductId,
                Quantity = dto.Quantity
            });
        }

        await _unitOfWork.SaveChangesAsync();

        var updated = await _unitOfWork.Carts.GetCartByUserIdAsync(userId);
        return Result<CartDto>.Success(_mapper.Map<CartDto>(updated), "Item added to cart.");
    }

    public async Task<Result<CartDto>> UpdateCartItemAsync(string userId, UpdateCartItemDto dto)
    {
        var cart = await _unitOfWork.Carts.GetCartByUserIdAsync(userId);
        if (cart == null)
            return Result<CartDto>.Failure("Cart not found.");

        var item = await _unitOfWork.Carts.GetCartItemAsync(cart.Id, dto.ProductId);
        if (item == null)
            return Result<CartDto>.Failure("Item not found in cart.");

        var product = await _unitOfWork.Products.GetByIdAsync(dto.ProductId);
        if (product != null && product.StockQuantity < dto.Quantity)
            return Result<CartDto>.Failure($"Insufficient stock. Available: {product.StockQuantity}.");

        item.Quantity = dto.Quantity;
        await _unitOfWork.SaveChangesAsync();

        var updated = await _unitOfWork.Carts.GetCartByUserIdAsync(userId);
        return Result<CartDto>.Success(_mapper.Map<CartDto>(updated), "Cart updated.");
    }

    public async Task<Result<CartDto>> RemoveFromCartAsync(string userId, int productId)
    {
        var cart = await _unitOfWork.Carts.GetCartByUserIdAsync(userId);
        if (cart == null)
            return Result<CartDto>.Failure("Cart not found.");

        var item = await _unitOfWork.Carts.GetCartItemAsync(cart.Id, productId);
        if (item == null)
            return Result<CartDto>.Failure("Item not found in cart.");

        cart.CartItems.Remove(item);
        await _unitOfWork.SaveChangesAsync();

        var updated = await _unitOfWork.Carts.GetCartByUserIdAsync(userId);
        return Result<CartDto>.Success(_mapper.Map<CartDto>(updated), "Item removed from cart.");
    }
}
