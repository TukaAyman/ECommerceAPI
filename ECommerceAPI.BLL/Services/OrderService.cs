using AutoMapper;
using ECommerceAPI.BLL.Interfaces;
using ECommerceAPI.Common.DTOs.Order;
using ECommerceAPI.Common.Entities;
using ECommerceAPI.Common.Results;
using ECommerceAPI.DAL.Repositories.Interfaces;
using Microsoft.Extensions.Logging;

namespace ECommerceAPI.BLL.Services;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<OrderService> _logger;

    public OrderService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<OrderService> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<Result<OrderDto>> PlaceOrderAsync(string userId)
    {
        var cart = await _unitOfWork.Carts.GetCartByUserIdAsync(userId);
        if (cart == null || !cart.CartItems.Any())
            return Result<OrderDto>.Failure("Your cart is empty. Add items before placing an order.");

        // Validate stock
        foreach (var item in cart.CartItems)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);
            if (product == null)
                return Result<OrderDto>.Failure($"Product ID {item.ProductId} no longer exists.");
            if (product.StockQuantity < item.Quantity)
                return Result<OrderDto>.Failure($"Insufficient stock for '{product.Name}'. Available: {product.StockQuantity}.");
        }

        // Create order
        var orderItems = cart.CartItems.Select(ci => new OrderItem
        {
            ProductId = ci.ProductId,
            Quantity = ci.Quantity,
            Price = ci.Product.Price
        }).ToList();

        var order = new Order
        {
            UserId = userId,
            OrderDate = DateTime.UtcNow,
            TotalAmount = orderItems.Sum(oi => oi.Price * oi.Quantity),
            Status = OrderStatus.Pending,
            OrderItems = orderItems
        };

        await _unitOfWork.Orders.AddAsync(order);

        // Deduct stock
        foreach (var item in cart.CartItems)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);
            product!.StockQuantity -= item.Quantity;
            _unitOfWork.Products.Update(product);
        }

        // Clear cart
        cart.CartItems.Clear();

        await _unitOfWork.SaveChangesAsync();

        var placed = await _unitOfWork.Orders.GetOrderWithItemsAsync(order.Id);
        _logger.LogInformation("Order placed: ID {OrderId} for User {UserId}, Total: {Total}", order.Id, userId, order.TotalAmount);

        return Result<OrderDto>.Success(_mapper.Map<OrderDto>(placed), "Order placed successfully.");
    }

    public async Task<Result<IEnumerable<OrderDto>>> GetOrderHistoryAsync(string userId)
    {
        var orders = await _unitOfWork.Orders.GetOrdersByUserIdAsync(userId);
        return Result<IEnumerable<OrderDto>>.Success(_mapper.Map<IEnumerable<OrderDto>>(orders));
    }

    public async Task<Result<OrderDto>> GetOrderByIdAsync(string userId, int orderId)
    {
        var order = await _unitOfWork.Orders.GetOrderWithItemsAsync(orderId);
        if (order == null)
            return Result<OrderDto>.Failure($"Order with ID {orderId} not found.");

        // Users can only see their own orders; Admins can see all (handled in controller via policy)
        if (order.UserId != userId)
            return Result<OrderDto>.Failure("You do not have permission to view this order.");

        return Result<OrderDto>.Success(_mapper.Map<OrderDto>(order));
    }
}
