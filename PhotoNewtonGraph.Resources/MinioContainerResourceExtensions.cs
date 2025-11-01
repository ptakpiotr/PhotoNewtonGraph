using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;
using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;

namespace PhotoNewtonGraph.Resources;

public static class MinioContainerResourceExtensions
{
    public static IResourceBuilder<MinioContainerResource> AddMinio(this IDistributedApplicationBuilder builder,
        string name, ParameterResource minioUser, ParameterResource minioPassword, ParameterResource minioBucket,
        string? imageTag = null)
    {
        var minioContainerResource = new MinioContainerResource(name, imageTag);

        return builder.AddResource(minioContainerResource)
            .WithImage("minio/minio", imageTag)
            .WithImageRegistry("docker.io")
            .WithEnvironment("MINIO_ROOT_USER", minioUser)
            .WithEnvironment("MINIO_ROOT_PASSWORD", minioPassword)
            .WithEnvironment("MINIO_BUCKET_NAME", minioBucket)
            .WithHttpEndpoint(9000, 9000, "interface")
            .WithHttpEndpoint(9001, 9001, "admin-console")
            .WithUrlForEndpoint("interface", (m) => { m.DisplayLocation = UrlDisplayLocation.DetailsOnly; })
            .WithUrlForEndpoint("admin-console", (m) =>
            {
                m.DisplayLocation = UrlDisplayLocation.SummaryAndDetails;
                m.DisplayText = "Minio admin console";
            })
            .WithLifetime(ContainerLifetime.Persistent)
            .WithArgs("server", "/data", "--console-address", ":9001")
            .WithCommand("create-bucket", "Create bucket", async (_) =>
            {
                using var client =
                    new AmazonS3Client(
                        new BasicAWSCredentials(await minioUser.GetValueAsync(CancellationToken.None),
                            await minioPassword.GetValueAsync(CancellationToken.None)), new AmazonS3Config()
                        {
                            ServiceURL = minioContainerResource.GetEndpoint("interface").Url,
                            ForcePathStyle = true
                        });
                var bucketName = await minioBucket.GetValueAsync(CancellationToken.None);

                var req = new PutBucketRequest()
                {
                    BucketName = bucketName,
                };

                var res = await client.PutBucketAsync(req);

                return new ExecuteCommandResult()
                {
                    Success = true
                };
            }, new()
            {
                IconName = "BookDatabaseColor",
                ConfirmationMessage = "Are you sure you want to create bucket?",
            });
    }
}