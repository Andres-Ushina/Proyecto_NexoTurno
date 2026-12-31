using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using NexoTurno.Infrastructure.Persistence;
using NexoTurno.Application.Tenancy;

namespace NexoTurno.Web;

public sealed class DesignTimeNexoTurnoDbContextFactory : IDesignTimeDbContextFactory<NexoTurnoDbContext>
{
    public NexoTurnoDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets<DesignTimeNexoTurnoDbContextFactory>(optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration.GetConnectionString("Postgres");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "PostgreSQL connection string is missing. Set ConnectionStrings:Postgres using user secrets or an environment variable.");
        }

        var options = new DbContextOptionsBuilder<NexoTurnoDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new NexoTurnoDbContext(options, new TenantContext());
    }
}
