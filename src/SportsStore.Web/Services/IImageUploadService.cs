namespace SportsStore.Web.Services;

public interface IImageUploadService
{
    Task<(bool Success, string? RelativeUrl, string? ErrorMessage)> SaveImageAsync(IFormFile file);
    void DeleteImageIfUploaded(string? relativeUrl);
}
