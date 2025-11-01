using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PhotoNewtonGraph.Api.Data.Specifications;

public class ExternalRegistrationConfiguration : IEntityTypeConfiguration<ExternalRegistration>
{
    public void Configure(EntityTypeBuilder<ExternalRegistration> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.ApiKey)
            .HasMaxLength(250);
        builder.HasIndex(x => x.ApiKey)
            .IsUnique();
    }
}