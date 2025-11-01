namespace PhotoNewtonGraph.Api.Models;

public class ExternalRegistration
{
    public Guid Id { get; set; }

    public string ApiKey { get; set; } = null!;

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public bool IsDisabled { get; set; }
}