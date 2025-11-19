using Fit.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Fit.Api;

public class AppDbContextFactory : IDesignTimeDbContextFactory<FitDbContext>
{
    public FitDbContext CreateDbContext(string[] args)
    {
        var cfg = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: true)
            .AddUserSecrets<Program>(optional: true)
            .AddEnvironmentVariables()
            .Build();

        var cs = cfg.GetConnectionString("Default")
                 ?? throw new InvalidOperationException("Missing ConnectionStrings:Default");

        var opts = new DbContextOptionsBuilder<FitDbContext>()
            .UseSqlServer(cs, sql => sql.EnableRetryOnFailure())
            .Options;

        return new FitDbContext(opts);
    }
}
