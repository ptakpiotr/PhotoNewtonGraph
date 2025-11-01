using Azure;
using Azure.AI.Vision.ImageAnalysis;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.AddNpgsqlDbContext<AppDbContext>("photo-newton-postgres");

builder.Services.AddDaprClient();
builder.Services.AddOpenApi();
builder.Services.AddHttpClient<ICalculateService, CalculateService>((_, client) =>
{
    client.BaseAddress = new Uri("https://newton");
});

builder.Services.AddSingleton<ImageAnalysisClient>((_) => new ImageAnalysisClient(
    new Uri(builder.Configuration["CVUrl"] ?? string.Empty),
    new AzureKeyCredential(builder.Configuration["CVKey"] ?? string.Empty))
);
builder.Services.AddScoped<IImageOcrService, ImageOcrService>();

var app = builder.Build();

app.UseCloudEvents();

app.MapDefaultEndpoints();

app.MapGet("/", () => Results.Ok(":)"));

app.MapPost("/",
    async ([FromForm] IFormFile attachment, IImageOcrService ocrService, ICalculateService calculateService,
        CancellationToken token) =>
    {
        var req = await ocrService.GetImageOcrCalculateRequestAsync(attachment)
            .ConfigureAwait(ConfigureAwaitOptions.None);

        if (req is null)
        {
            return Results.BadRequest();
        }

        var res = await calculateService.CalculateAsync(req, token)
            .ConfigureAwait(ConfigureAwaitOptions.None);

        return Results.Ok(res);
    }).DisableAntiforgery();

app.Lifetime.ApplicationStarted.Register(() =>
{
    using var scope = app.Services.CreateScope();
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<AppDbContext>();
    context.Database.Migrate();
});

if (builder.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.Run();