using ECommerceAPI.BLL.Interfaces;
using ECommerceAPI.Common.DTOs.Image;
using ECommerceAPI.Common.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace ECommerceAPI.BLL.Services;

public class ImageService : IImageService
{
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
    private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5MB
    private readonly ILogger<ImageService> _logger;

    public ImageService(ILogger<ImageService> logger)
    {
        _logger = logger;
    }

    public async Task<Result<ImageUploadResponseDto>> UploadImageAsync(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return Result<ImageUploadResponseDto>.Failure("No file provided.");

        if (file.Length > MaxFileSizeBytes)
            return Result<ImageUploadResponseDto>.Failure("File size exceeds the maximum limit of 5MB.");

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
            return Result<ImageUploadResponseDto>.Failure($"File type not allowed. Allowed types: {string.Join(", ", AllowedExtensions)}");

        var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
        Directory.CreateDirectory(uploadsFolder);

        var uniqueFileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadsFolder, uniqueFileName);

        await using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);

        var imageUrl = $"/uploads/{uniqueFileName}";
        _logger.LogInformation("Image uploaded: {FileName} -> {Url}", file.FileName, imageUrl);

        return Result<ImageUploadResponseDto>.Success(new ImageUploadResponseDto
        {
            ImageUrl = imageUrl,
            FileName = uniqueFileName
        }, "Image uploaded successfully.");
    }
}
