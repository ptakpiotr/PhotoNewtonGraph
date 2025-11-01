using Projects;
using PhotoNewtonGraph.Resources;

var builder = DistributedApplication.CreateBuilder(args);

var minioUser = builder.AddParameter("minio-user", secret: true);
var minioPassword = builder.AddParameter("minio-password", secret: true);
var minioBucket = builder.AddParameter("minio-bucket");
var cvUrl = builder.AddParameter("cv-url", secret: true);
var cvKey = builder.AddParameter("cv-key", secret: true);

var mathSolverPostgres = builder.AddPostgres("photo-newton-postgres")
    .WithImage("postgres:14.17-bookworm")
    .WithDataVolume("photo-newton-postgres-volume")
    .WithLifetime(ContainerLifetime.Persistent);

var mathSolverObjectStore = builder
    .AddMinio("photo-newton-object-store", minioUser.Resource, minioPassword.Resource,
        minioBucket.Resource, "RELEASE.2025-03-12T18-04-18Z-cpuv1");

minioUser.WithParentRelationship(mathSolverObjectStore);
minioUser.WithParentRelationship(mathSolverObjectStore);
minioBucket.WithParentRelationship(mathSolverObjectStore);

var mathSolverGraphDrawer = builder
    .AddProject<PhotoNewtonGraph_Drawer>("photo-newton-graph-drawer", "http")
    .WithDaprSidecar()
    .WithEnvironment("MINIO_URL", mathSolverObjectStore.GetEndpoint("interface"))
    .WithEnvironment("MINIO_ACCESS_KEY", minioUser.Resource)
    .WithEnvironment("MINIO_SECRET_ACCESS_KEY", minioPassword.Resource)
    .WithEnvironment("MINIO_BUCKET_NAME", minioBucket.Resource)
    .WithHttpHealthCheck("/")
    .WaitFor(mathSolverObjectStore);

var newtonApi = builder.AddExternalService("newton", "https://newton.vercel.app")
    .WithHttpHealthCheck("/");

var photoNewtonApi = builder.AddProject<Projects.PhotoNewtonGraph_Api>("photo-newton-api", "http")
    .WithReference(mathSolverPostgres)
    .WithReference(newtonApi)
    .WithDaprSidecar()
    .WithEnvironment("CVUrl", cvUrl.Resource)
    .WithEnvironment("CVKey", cvKey.Resource)
    .WithHttpHealthCheck("/")
    .WaitFor(mathSolverPostgres)
    .WaitFor(mathSolverGraphDrawer);

cvKey.WithParentRelationship(photoNewtonApi);
cvUrl.WithParentRelationship(photoNewtonApi);

builder.Build().Run();