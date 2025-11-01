namespace PhotoNewtonGraph.Api.Models.DTO;

public class CalculationDto
{
    public string Operation { get; set; } = null!;

    public string Expression { get; set; } = null!;

    public string Result { get; set; } = null!;
}