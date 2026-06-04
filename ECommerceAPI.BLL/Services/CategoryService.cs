using AutoMapper;
using ECommerceAPI.BLL.Interfaces;
using ECommerceAPI.Common.DTOs.Category;
using ECommerceAPI.Common.Entities;
using ECommerceAPI.Common.Results;
using ECommerceAPI.DAL.Repositories.Interfaces;
using Microsoft.Extensions.Logging;

namespace ECommerceAPI.BLL.Services;

public class CategoryService : ICategoryService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<CategoryService> _logger;

    public CategoryService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<CategoryService> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<Result<IEnumerable<CategoryDto>>> GetAllAsync()
    {
        var categories = await _unitOfWork.Categories.GetAllAsync();
        return Result<IEnumerable<CategoryDto>>.Success(_mapper.Map<IEnumerable<CategoryDto>>(categories));
    }

    public async Task<Result<CategoryDto>> GetByIdAsync(int id)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(id);
        if (category == null)
            return Result<CategoryDto>.Failure($"Category with ID {id} not found.");
        return Result<CategoryDto>.Success(_mapper.Map<CategoryDto>(category));
    }

    public async Task<Result<CategoryDto>> CreateAsync(CreateCategoryDto dto)
    {
        if (await _unitOfWork.Categories.ExistsByNameAsync(dto.Name))
            return Result<CategoryDto>.Failure($"A category named '{dto.Name}' already exists.");

        var category = _mapper.Map<Category>(dto);
        await _unitOfWork.Categories.AddAsync(category);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Category created: {Name}", category.Name);
        return Result<CategoryDto>.Success(_mapper.Map<CategoryDto>(category), "Category created successfully.");
    }

    public async Task<Result<CategoryDto>> UpdateAsync(int id, UpdateCategoryDto dto)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(id);
        if (category == null)
            return Result<CategoryDto>.Failure($"Category with ID {id} not found.");

        if (await _unitOfWork.Categories.ExistsByNameAsync(dto.Name, id))
            return Result<CategoryDto>.Failure($"A category named '{dto.Name}' already exists.");

        _mapper.Map(dto, category);
        _unitOfWork.Categories.Update(category);
        await _unitOfWork.SaveChangesAsync();

        return Result<CategoryDto>.Success(_mapper.Map<CategoryDto>(category), "Category updated successfully.");
    }

    public async Task<Result> DeleteAsync(int id)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(id);
        if (category == null)
            return Result.Failure($"Category with ID {id} not found.");

        _unitOfWork.Categories.Remove(category);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Category deleted: ID {Id}", id);
        return Result.Success("Category deleted successfully.");
    }

    public async Task<Result<CategoryDto>> UpdateImageAsync(int id, string imageUrl)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(id);
        if (category == null)
            return Result<CategoryDto>.Failure($"Category with ID {id} not found.");

        category.ImageUrl = imageUrl;
        _unitOfWork.Categories.Update(category);
        await _unitOfWork.SaveChangesAsync();

        return Result<CategoryDto>.Success(_mapper.Map<CategoryDto>(category), "Category image updated successfully.");
    }
}
