namespace PhotoNewtonGraph.Api.Services;

public interface ICalculateService
{
    Task<CalculationResults> CalculateAsync(CalculateDto dto, CancellationToken token);
}