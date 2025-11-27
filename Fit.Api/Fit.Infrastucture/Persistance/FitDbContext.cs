using Fit.Domain.Entities;
using Fit.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Fit.Infrastructure.Persistance;

public class FitDbContext : DbContext, IFitDbContext
{
    public FitDbContext(DbContextOptions<FitDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Exercise> Exercises => Set<Exercise>();

    public DbSet<MuscleGroup> MuscleGroups => Set<MuscleGroup>();
    public DbSet<ExerciseSet> ExerciseSets => Set<ExerciseSet>();

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => base.SaveChangesAsync(cancellationToken);
}

