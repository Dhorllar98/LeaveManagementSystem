using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using LeaveManagement.Application.Interfaces;
using LeaveManagement.Domain.Exceptions;
using Microsoft.AspNetCore.Http;

namespace LeaveManagement.Infrastructure.Services;

public class CloudinaryService : IPhotoService
{
    private readonly Cloudinary _cloudinary;

    public CloudinaryService(Cloudinary cloudinary)
    {
        _cloudinary = cloudinary ?? throw new ArgumentNullException(nameof(cloudinary));
    }

    public async Task<string> UploadImageAsync(IFormFile file, CancellationToken cancellationToken = default)
    {
        if (file == null || file.Length == 0)
        {
            throw new ValidationException("Invalid file provided.");
        }

        await using var stream = file.OpenReadStream();

        var uploadParams = new ImageUploadParams
        {
            File = new FileDescription(file.FileName, stream),
            Folder = "organization-logos",
            Transformation = new Transformation().Width(500).Height(500).Crop("limit")
        };

        var uploadResult = await _cloudinary.UploadAsync(uploadParams, cancellationToken);

        if (uploadResult.Error != null)
        {
            throw new InvalidOperationException($"Cloudinary upload failed: {uploadResult.Error.Message}");
        }

        return uploadResult.SecureUrl.ToString();
    }

    public async Task<string> UploadDocumentAsync(
        IFormFile file,
        string folder = "employee-documents",
        CancellationToken cancellationToken = default)
    {
        if (file == null || file.Length == 0)
        {
            throw new ValidationException("Invalid file provided.");
        }

        await using var stream = file.OpenReadStream();
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var isImage = extension is ".jpg" or ".jpeg" or ".png" or ".gif" or ".webp";

        if (isImage)
        {
            var imageParams = new ImageUploadParams
            {
                File = new FileDescription(file.FileName, stream),
                Folder = folder
            };

            var imageResult = await _cloudinary.UploadAsync(imageParams, cancellationToken);
            if (imageResult.Error != null)
            {
                throw new InvalidOperationException($"Cloudinary upload failed: {imageResult.Error.Message}");
            }

            return imageResult.SecureUrl.ToString();
        }
        else
        {
            var rawParams = new RawUploadParams
            {
                File = new FileDescription(file.FileName, stream),
                Folder = folder
            };

            var rawResult = await _cloudinary.UploadAsync(rawParams, "raw", cancellationToken); if (rawResult.Error != null)
            {
                throw new InvalidOperationException($"Cloudinary upload failed: {rawResult.Error.Message}");
            }

            return rawResult.SecureUrl.ToString();
        }
    }
}