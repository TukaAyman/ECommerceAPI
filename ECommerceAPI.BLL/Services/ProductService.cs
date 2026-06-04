using AutoMapper;
using ECommerceAPI.BLL.Interfaces;
using ECommerceAPI.Common.DTOs.Product;
using ECommerceAPI.Common.Entities;
using ECommerceAPI.Common.Results;
using ECommerceAPI.DAL.Repositories.Interfaces;
using Microsoft.Extensions.Logging;

namespace ECommerceAPI.BLL.Services;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<ProductService> _logger;

    public ProductService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<ProductService> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<Result<PagedProductDto>> GetPagedAsync(ProductQueryDto query)
    {
        if (query.PageNumber < 1) query.PageNumber = 1;
        if (query.PageSize < 1 || query.PageSize > 100) query.PageSize = 10;

        var (items, totalCount) = await _unitOfWork.Products.GetPagedAsync(query);

        var result = new PagedProductDto
        {
            Items = _mapper.Map<IEnumerable<ProductDto>>(items),
            TotalCount = totalCount,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize
        };

        return Result<PagedProductDto>.Success(result);
    }

    public async Task<Result<ProductDto>> GetByIdAsync(int id)
    {
        var product = await _unitOfWork.Products.GetByIdWithCategoryAsync(id);
        if (product == null)
            return Result<ProductDto>.Failure($"Product with ID {id} not found.");
        return Result<ProductDto>.Success(_mapper.Map<ProductDto>(product));
    }

    public async Task<Result<ProductDto>> CreateAsync(CreateProductDto dto)
    {
        var categoryExists = await _unitOfWork.Categories.AnyAsync(c => c.Id == dto.CategoryId);
        if (!categoryExists)
            return Result<ProductDto>.Failure($"Category with ID {dto.CategoryId} not found.");

        var product = _mapper.Map<Product>(dto);
        await _unitOfWork.Products.AddAsync(product);
        await _unitOfWork.SaveChangesAsync();

        var created = await _unitOfWork.Products.GetByIdWithCategoryAsync(product.Id);
        _logger.LogInformation("Product created: {Name}", product.Name);
        return Result<ProductDto>.Success(_mapper.Map<ProductDto>(created!), "Product created successfully.");
    }

    public async Task<Result<ProductDto>> UpdateAsync(int id, UpdateProductDto dto)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id);
        if (product == null)
            return Result<ProductDto>.Failure($"Product with ID {id} not found.");

        var categoryExists = await _unitOfWork.Categories.AnyAsync(c => c.Id == dto.CategoryId);
        if (!categoryExists)
            return Result<ProductDto>.Failure($"Category with ID {dto.CategoryId} not found.");

        _mapper.Map(dto, product);
        _unitOfWork.Products.Update(product);
        await _unitOfWork.SaveChangesAsync();

        var updated = await _unitOfWork.Products.GetByIdWithCategoryAsync(id);
        return Result<ProductDto>.Success(_mapper.Map<ProductDto>(updated!), "Product updated successfully.");
    }

    public async Task<Result> DeleteAsync(int id)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id);
        if (product == null)
            return Result.Failure($"Product with ID {id} not found.");

        _unitOfWork.Products.Remove(product);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Product deleted: ID {Id}", id);
        return Result.Success("Product deleted successfully.");
    }

    public async Task<Result<ProductDto>> UpdateImageAsync(int id, string imageUrl)
    {
        var product = await _unitOfWork.Products.GetByIdWithCategoryAsync(id);
        if (product == null)
            return Result<ProductDto>.Failure($"Product with ID {id} not found.");

        product.ImageUrl = imageUrl;
        _unitOfWork.Products.Update(product);
        await _unitOfWork.SaveChangesAsync();

        return Result<ProductDto>.Success(_mapper.Map<ProductDto>(product), "Product image updated successfully.");
    }
}
