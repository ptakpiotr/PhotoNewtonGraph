namespace PhotoNewtonGraph.Api.Models;

public class CalculationResults
{
    public Guid Id { get; set; }

    public string Operation { get; set; } = null!;

    public string Expression { get; set; } = null!;

    public string Result { get; set; } = null!;

    public string Location { get; set; } = null!;
}