using Fit.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Fit.Infrastructure.Persistance;

public class FitDbContext : DbContext
{
    public FitDbContext(DbContextOptions<FitDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Exercise> Exercises => Set<Exercise>();
    public DbSet<ExerciseSet> ExerciseSets => Set<ExerciseSet>();
    public DbSet<MuscleGroup> MuscleGroups => Set<MuscleGroup>();
    public DbSet<UserProfile> UsersProfile => Set<UserProfile>();
    public DbSet<Workout> Workour => Set<Workout>();
    public DbSet<WorkoutExercise> WorkoutExercise => Set<WorkoutExercise>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FitDbContext).Assembly);
    }
}

