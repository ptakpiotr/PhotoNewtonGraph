namespace PhotoNewtonGraph.Api.Services;

public interface IImageOcrService
{
    Task<CalculateDto?> GetImageOcrCalculateRequestAsync(IFormFile attachment);
}