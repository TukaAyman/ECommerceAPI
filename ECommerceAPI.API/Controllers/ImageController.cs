using ECommerceAPI.BLL.Interfaces;
using ECommerceAPI.Common.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceAPI.API.Controllers;

[ApiController]
[Route("api/image")]
public class ImageController : ControllerBase
{
    private readonly IImageService _imageService;

    public ImageController(IImageService imageService)
    {
        _imageService = imageService;
    }

    /// <summary>Upload a generic image. (Admin only)</summary>
    [HttpPost("upload")]
    [Authorize(Policy = AuthConstants.AdminPolicy)]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        var result = await _imageService.UploadImageAsync(file);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
