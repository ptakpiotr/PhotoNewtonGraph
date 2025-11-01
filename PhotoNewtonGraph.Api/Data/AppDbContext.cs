using Microsoft.EntityFrameworkCore;

namespace PhotoNewtonGraph.Api.Data;

public class AppDbContext(DbContextOptions options):DbContext(options)
{
    public DbSet<ExternalRegistration> Registrations => Set<ExternalRegistration>();

    public DbSet<CalculationResults> CalculationResults => Set<CalculationResults>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(Program).Assembly);
    }
}