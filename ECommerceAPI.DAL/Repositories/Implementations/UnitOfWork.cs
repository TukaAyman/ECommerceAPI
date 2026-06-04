using ECommerceAPI.DAL.Data;
using ECommerceAPI.DAL.Repositories.Interfaces;
using ECommerceAPI.DAL.Repositories.Implementations;

namespace ECommerceAPI.DAL.Repositories.Implementations;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private ICategoryRepository? _categories;
    private IProductRepository? _products;
    private ICartRepository? _carts;
    private IOrderRepository? _orders;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
    }

    public ICategoryRepository Categories
        => _categories ??= new CategoryRepository(_context);

    public IProductRepository Products
        => _products ??= new ProductRepository(_context);

    public ICartRepository Carts
        => _carts ??= new CartRepository(_context);

    public IOrderRepository Orders
        => _orders ??= new OrderRepository(_context);

    public async Task<int> SaveChangesAsync()
        => await _context.SaveChangesAsync();

    public void Dispose()
        => _context.Dispose();
}
