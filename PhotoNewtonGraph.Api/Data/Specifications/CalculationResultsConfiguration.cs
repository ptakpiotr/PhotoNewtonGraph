using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PhotoNewtonGraph.Api.Data.Specifications;

public class CalculationResultsConfiguration : IEntityTypeConfiguration<CalculationResults>
{
    public void Configure(EntityTypeBuilder<CalculationResults> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.HasIndex("Operation", "Expression")
            .IsUnique();
        
        builder.Property(x => x.Expression).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Operation).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Result).HasMaxLength(100).IsRequired();
    }
}