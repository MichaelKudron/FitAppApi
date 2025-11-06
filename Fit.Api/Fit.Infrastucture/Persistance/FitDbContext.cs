using Fit.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Fit.Infrastructure.Persistance;

public class FitDbContext : DbContext
{
    public FitDbContext(DbContextOptions<FitDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FitDbContext).Assembly);
    }
}

