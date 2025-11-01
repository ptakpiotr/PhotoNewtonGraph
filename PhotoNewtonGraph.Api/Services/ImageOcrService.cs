using Azure.AI.Vision.ImageAnalysis;
using OpenCvSharp;

namespace PhotoNewtonGraph.Api.Services;

public class ImageOcrService(ImageAnalysisClient client) : IImageOcrService
{
    public async Task<CalculateDto?> GetImageOcrCalculateRequestAsync(IFormFile attachment)
    {
        await using var st = attachment.OpenReadStream();
        var im = Cv2.ImDecode(BinaryData.FromStream(st).ToArray(), ImreadModes.Grayscale);
        var blurred = new Mat();
        Cv2.GaussianBlur(im, blurred, new Size(3, 3), 0);

        var cvResp = await client.AnalyzeAsync(BinaryData.FromBytes(blurred.ToBytes()),
            VisualFeatures.Read);

        if (cvResp != null)
        {
            var expr = cvResp.Value.Read.Blocks.FirstOrDefault()?.Lines.FirstOrDefault()?.Text;

            CalculateDto dto = new()
            {
                Operation = "derive",
                Expression = expr?.Replace(" ", "")?.ToLower() ?? string.Empty,
            };

            return dto;
        }

        return null;
    }
}