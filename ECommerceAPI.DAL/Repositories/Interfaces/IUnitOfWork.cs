using ECommerceAPI.DAL.Data;
using ECommerceAPI.DAL.Repositories.Interfaces;
using ECommerceAPI.DAL.Repositories.Implementations;

namespace ECommerceAPI.DAL.Repositories.Interfaces;

public interface IUnitOfWork : IDisposable
{
    ICategoryRepository Categories { get; }
    IProductRepository Products { get; }
    ICartRepository Carts { get; }
    IOrderRepository Orders { get; }
    Task<int> SaveChangesAsync();
}
