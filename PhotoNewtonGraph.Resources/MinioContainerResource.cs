using Aspire.Hosting.ApplicationModel;

namespace PhotoNewtonGraph.Resources;

public sealed class MinioContainerResource(string name, string? imageTag = "RELEASE.2025-03-12T18-04-18Z-cpuv1") : ContainerResource(name)
{
    
}