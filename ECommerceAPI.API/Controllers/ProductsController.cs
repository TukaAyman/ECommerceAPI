using ECommerceAPI.BLL.Interfaces;
using ECommerceAPI.Common.DTOs.Product;
using ECommerceAPI.Common.Helpers;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceAPI.API.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;
    private readonly IValidator<CreateProductDto> _createValidator;
    private readonly IValidator<UpdateProductDto> _updateValidator;

    public ProductsController(IProductService productService,
        IValidator<CreateProductDto> createValidator,
        IValidator<UpdateProductDto> updateValidator)
    {
        _productService = productService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    /// <summary>Get products with optional search, filter, sort, and pagination.</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] ProductQueryDto query)
    {
        var result = await _productService.GetPagedAsync(query);
        return Ok(result);
    }

    /// <summary>Get product details by ID.</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _productService.GetByIdAsync(id);
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    /// <summary>Create a new product. (Admin only)</summary>
    [HttpPost]
    [Authorize(Policy = AuthConstants.AdminPolicy)]
    public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
    {
        var validation = await _createValidator.ValidateAsync(dto);
        if (!validation.IsValid)
            return BadRequest(new { IsSuccess = false, Errors = validation.Errors.Select(e => e.ErrorMessage) });

        var result = await _productService.CreateAsync(dto);
        return result.IsSuccess ? CreatedAtAction(nameof(GetById), new { id = result.Data?.Id }, result) : BadRequest(result);
    }

    /// <summary>Update a product. (Admin only)</summary>
    [HttpPut("{id:int}")]
    [Authorize(Policy = AuthConstants.AdminPolicy)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductDto dto)
    {
        var validation = await _updateValidator.ValidateAsync(dto);
        if (!validation.IsValid)
            return BadRequest(new { IsSuccess = false, Errors = validation.Errors.Select(e => e.ErrorMessage) });

        var result = await _productService.UpdateAsync(id, dto);
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    /// <summary>Delete a product. (Admin only)</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Policy = AuthConstants.AdminPolicy)]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _productService.DeleteAsync(id);
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    /// <summary>Upload or replace a product image. (Admin only)</summary>
    [HttpPost("{id:int}/image")]
    [Authorize(Policy = AuthConstants.AdminPolicy)]
    public async Task<IActionResult> UploadImage(int id, [FromServices] IImageService imageService, IFormFile file)
    {
        var uploadResult = await imageService.UploadImageAsync(file);
        if (!uploadResult.IsSuccess)
            return BadRequest(uploadResult);

        var result = await _productService.UpdateImageAsync(id, uploadResult.Data!.ImageUrl);
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }
}
