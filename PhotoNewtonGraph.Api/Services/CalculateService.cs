using Dapr.Client;
using Microsoft.EntityFrameworkCore;

namespace PhotoNewtonGraph.Api.Services;

public class CalculateService(HttpClient client, AppDbContext context, DaprClient daprClient) : ICalculateService
{
    public async Task<CalculationResults> CalculateAsync(CalculateDto dto, CancellationToken token)
    {
        var dbExists = await context.CalculationResults.FirstOrDefaultAsync(f => f.Operation == dto.Operation
            && f.Expression == dto.Expression).ConfigureAwait(ConfigureAwaitOptions.None);

        if (dbExists is not null)
        {
            return dbExists;
        }

        var reqUri = $"/api/v2/{dto.Operation}/{dto.Expression}";

        var res = await client.GetFromJsonAsync<CalculationDto>(reqUri, cancellationToken: token)
            .ConfigureAwait(ConfigureAwaitOptions.None);

        if (res is null)
        {
            throw new Exception("Calculation result is null");
        }

        var cRes = new CalculationResults()
        {
            Operation = dto.Operation,
            Expression = dto.Expression,
            Result = res.Result
        };

        var daprRequestContent = new DaprExpr()
        {
            Expression = res.Result,
            FileName = $"{Guid.CreateVersion7()}.png"
        };

        using var httpClient = daprClient.CreateInvokableHttpClient("photo-newton-graph-drawer");
        await httpClient.PostAsJsonAsync("graph", daprRequestContent, token)
            .ConfigureAwait(ConfigureAwaitOptions.None);

        cRes.Location = daprRequestContent.FileName;

        await context.CalculationResults.AddAsync(cRes, token).ConfigureAwait(false);

        await context.SaveChangesAsync(token)
            .ConfigureAwait(ConfigureAwaitOptions.None);


        return cRes;
    }
}