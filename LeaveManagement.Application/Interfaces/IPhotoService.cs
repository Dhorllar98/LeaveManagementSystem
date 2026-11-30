using Microsoft.AspNetCore.Http;

public interface IPhotoService
{
    Task<string> UploadImageAsync(IFormFile file, CancellationToken cancellationToken = default);
    Task<string> UploadDocumentAsync(IFormFile file, string folder = "employee-documents", CancellationToken cancellationToken = default);
}