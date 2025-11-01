using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.AspNetCore.Mvc;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddSingleton<IAmazonS3, AmazonS3Client>((_) => new AmazonS3Client(new BasicAWSCredentials(
    builder.Configuration["MINIO_ACCESS_KEY"],
    builder.Configuration["MINIO_SECRET_ACCESS_KEY"]), new AmazonS3Config()
{
    ServiceURL = builder.Configuration["MINIO_URL"],
    ForcePathStyle = true
}));
builder.Services.AddSingleton<IPythonService, PythonService>();
builder.Services.AddOpenApi();
builder.Services.AddOutputCache();

var app = builder.Build();

app.UseOutputCache();

app.MapPost("/graph", ([FromBody] GraphRequestData data, [FromServices] IPythonService pythonService) =>
{
    var fileLocation = pythonService.GenerateGraph(data.Expression, data.FileName);

    return Results.Ok(fileLocation);
}).CacheOutput(x => x.Expire(TimeSpan.FromHours(1)));

app.MapGet("/", () => { return Results.Ok(); });

app.MapGet("/graph/{id}", async ([FromRoute] string id, [FromServices] IAmazonS3 s3, CancellationToken token) =>
{
    var req = new GetPreSignedUrlRequest()
    {
        BucketName = builder.Configuration["MINIO_BUCKET_NAME"],
        Key = id,
        Expires = DateTime.Now.AddHours(1)
    };

    var resp = await s3.GetPreSignedURLAsync(req).ConfigureAwait(false);

    return Results.Ok(resp);
});

if (builder.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.Run();