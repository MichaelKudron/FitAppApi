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
    public DbSet<Workout> Workouts => Set<Workout>();
    public DbSet<WorkoutExercise> WorkoutExercises => Set<WorkoutExercise>();
    public DbSet<Friendship> Friendships => Set<Friendship>();

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => base.SaveChangesAsync(cancellationToken);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // To mówi bazie: "Zawsze miej te dane na start"
        modelBuilder.Entity<MuscleGroup>().HasData(
            new MuscleGroup { Id = 1, Name = "Klatka piersiowa", Description = "Chest" },
            new MuscleGroup { Id = 2, Name = "Plecy", Description = "Back" },
            new MuscleGroup { Id = 3, Name = "Nogi", Description = "Legs" },
            new MuscleGroup { Id = 4, Name = "Barki", Description = "Shoulders" },
            new MuscleGroup { Id = 5, Name = "Biceps", Description = "Arms" },
            new MuscleGroup { Id = 6, Name = "Triceps", Description = "Arms" },
            new MuscleGroup { Id = 7, Name = "Brzuch", Description = "Core" },
            new MuscleGroup { Id = 8, Name = "Cardio", Description = "Cardio" }
        );

        // Friendship configuration
        modelBuilder.Entity<Friendship>()
            .HasOne(f => f.Requester)
            .WithMany()
            .HasForeignKey(f => f.RequesterId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Friendship>()
            .HasOne(f => f.Addressee)
            .WithMany()
            .HasForeignKey(f => f.AddresseeId)
            .OnDelete(DeleteBehavior.Restrict);

        // Unique constraint: one friendship per user pair
        modelBuilder.Entity<Friendship>()
            .HasIndex(f => new { f.RequesterId, f.AddresseeId })
            .IsUnique();
    }
}

