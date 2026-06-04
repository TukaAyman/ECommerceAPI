using ECommerceAPI.Common.DTOs.Product;
using ECommerceAPI.Common.Entities;

namespace ECommerceAPI.DAL.Repositories.Interfaces;

public interface ICategoryRepository : IGenericRepository<Category>
{
    Task<bool> ExistsByNameAsync(string name, int? excludeId = null);
}

public interface IProductRepository : IGenericRepository<Product>
{
    Task<Product?> GetByIdWithCategoryAsync(int id);
    Task<(IEnumerable<Product> Items, int TotalCount)> GetPagedAsync(ProductQueryDto query);
}

public interface ICartRepository : IGenericRepository<Cart>
{
    Task<Cart?> GetCartByUserIdAsync(string userId);
    Task<CartItem?> GetCartItemAsync(int cartId, int productId);
}

public interface IOrderRepository : IGenericRepository<Order>
{
    Task<IEnumerable<Order>> GetOrdersByUserIdAsync(string userId);
    Task<Order?> GetOrderWithItemsAsync(int orderId);
}
