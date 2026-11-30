using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace VetClinic.Infrastructure.Postgres;

/// <summary>
/// Фабрика контекста для команд dotnet ef migrations
/// </summary>
public sealed class VetClinicDbContextFactory : IDesignTimeDbContextFactory<VetClinicDbContext>
{
    public VetClinicDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__vetclinic")
            ?? "Host=localhost;Port=5432;Database=vetclinic;Username=postgres;Password=postgres";

        var options = new DbContextOptionsBuilder<VetClinicDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new VetClinicDbContext(options);
    }
}
