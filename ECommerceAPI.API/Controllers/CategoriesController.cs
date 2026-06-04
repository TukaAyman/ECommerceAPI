using ECommerceAPI.BLL.Interfaces;
using ECommerceAPI.Common.DTOs.Category;
using ECommerceAPI.Common.Helpers;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceAPI.API.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categoryService;
    private readonly IImageService _imageService;
    private readonly IValidator<CreateCategoryDto> _createValidator;
    private readonly IValidator<UpdateCategoryDto> _updateValidator;

    public CategoriesController(
        ICategoryService categoryService,
        IImageService imageService,
        IValidator<CreateCategoryDto> createValidator,
        IValidator<UpdateCategoryDto> updateValidator)
    {
        _categoryService = categoryService;
        _imageService = imageService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    /// <summary>Get all categories.</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _categoryService.GetAllAsync();
        return Ok(result);
    }

    /// <summary>Get a category by ID.</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _categoryService.GetByIdAsync(id);
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    /// <summary>Create a new category. (Admin only)</summary>
    [HttpPost]
    [Authorize(Policy = AuthConstants.AdminPolicy)]
    public async Task<IActionResult> Create([FromBody] CreateCategoryDto dto)
    {
        var validation = await _createValidator.ValidateAsync(dto);
        if (!validation.IsValid)
            return BadRequest(new { IsSuccess = false, Errors = validation.Errors.Select(e => e.ErrorMessage) });

        var result = await _categoryService.CreateAsync(dto);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Data?.Id }, result)
            : BadRequest(result);
    }

    /// <summary>Update a category. (Admin only)</summary>
    [HttpPut("{id:int}")]
    [Authorize(Policy = AuthConstants.AdminPolicy)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCategoryDto dto)
    {
        var validation = await _updateValidator.ValidateAsync(dto);
        if (!validation.IsValid)
            return BadRequest(new { IsSuccess = false, Errors = validation.Errors.Select(e => e.ErrorMessage) });

        var result = await _categoryService.UpdateAsync(id, dto);
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    /// <summary>Delete a category. (Admin only)</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Policy = AuthConstants.AdminPolicy)]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _categoryService.DeleteAsync(id);
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    /// <summary>Upload or replace a category image. (Admin only)</summary>
    [HttpPost("{id:int}/image")]
    [Authorize(Policy = AuthConstants.AdminPolicy)]
    public async Task<IActionResult> UploadImage(int id, IFormFile file)
    {
        var uploadResult = await _imageService.UploadImageAsync(file);
        if (!uploadResult.IsSuccess)
            return BadRequest(uploadResult);

        var result = await _categoryService.UpdateImageAsync(id, uploadResult.Data!.ImageUrl);
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }
}
