using ECommerceAPI.Common.DTOs.Auth;
using ECommerceAPI.Common.DTOs.Cart;
using ECommerceAPI.Common.DTOs.Category;
using ECommerceAPI.Common.DTOs.Image;
using ECommerceAPI.Common.DTOs.Order;
using ECommerceAPI.Common.DTOs.Product;
using ECommerceAPI.Common.Results;
using Microsoft.AspNetCore.Http;

namespace ECommerceAPI.BLL.Interfaces;

public interface IAuthService
{
    Task<Result<AuthResponseDto>> RegisterAsync(RegisterDto dto);
    Task<Result<AuthResponseDto>> LoginAsync(LoginDto dto);
}

public interface ICategoryService
{
    Task<Result<IEnumerable<CategoryDto>>> GetAllAsync();
    Task<Result<CategoryDto>> GetByIdAsync(int id);
    Task<Result<CategoryDto>> CreateAsync(CreateCategoryDto dto);
    Task<Result<CategoryDto>> UpdateAsync(int id, UpdateCategoryDto dto);
    Task<Result> DeleteAsync(int id);
    Task<Result<CategoryDto>> UpdateImageAsync(int id, string imageUrl);
}

public interface IProductService
{
    Task<Result<PagedProductDto>> GetPagedAsync(ProductQueryDto query);
    Task<Result<ProductDto>> GetByIdAsync(int id);
    Task<Result<ProductDto>> CreateAsync(CreateProductDto dto);
    Task<Result<ProductDto>> UpdateAsync(int id, UpdateProductDto dto);
    Task<Result> DeleteAsync(int id);
    Task<Result<ProductDto>> UpdateImageAsync(int id, string imageUrl);
}

public interface ICartService
{
    Task<Result<CartDto>> GetCartAsync(string userId);
    Task<Result<CartDto>> AddToCartAsync(string userId, AddToCartDto dto);
    Task<Result<CartDto>> UpdateCartItemAsync(string userId, UpdateCartItemDto dto);
    Task<Result<CartDto>> RemoveFromCartAsync(string userId, int productId);
}

public interface IOrderService
{
    Task<Result<OrderDto>> PlaceOrderAsync(string userId);
    Task<Result<IEnumerable<OrderDto>>> GetOrderHistoryAsync(string userId);
    Task<Result<OrderDto>> GetOrderByIdAsync(string userId, int orderId);
}

public interface IImageService
{
    Task<Result<ImageUploadResponseDto>> UploadImageAsync(IFormFile file);
}

public interface IJwtService
{
    Task<string> GenerateTokenAsync(string userId, string email, IList<string> roles);
}
