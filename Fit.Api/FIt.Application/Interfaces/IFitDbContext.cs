using Fit.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Fit.Application.Interfaces
{
    public interface IFitDbContext
    {
        DbSet<User> Users { get; }
        DbSet<Exercise> Exercises { get; }
        DbSet<MuscleGroup> MuscleGroups { get; }
        DbSet<ExerciseSet> ExerciseSets { get; }
        DbSet<Workout> Workouts { get; }
        DbSet<WorkoutExercise> WorkoutExercises { get; }
        DbSet<Friendship> Friendships { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    }
}
