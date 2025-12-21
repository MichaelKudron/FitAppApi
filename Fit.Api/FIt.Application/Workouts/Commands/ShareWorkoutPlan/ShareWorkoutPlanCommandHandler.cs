using Fit.Application.Interfaces;
using Fit.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Fit.Application.Workouts.Commands.ShareWorkoutPlan
{
    public class ShareWorkoutPlanCommandHandler(IFitDbContext context) : IRequestHandler<ShareWorkoutPlanCommand>
    {
        public async Task Handle(ShareWorkoutPlanCommand request, CancellationToken cancellationToken)
        {
            var originalWorkout = await context.Workouts
                .Include(w => w.WorkoutExercises)
                    .ThenInclude(we => we.ExerciseSets)
                .FirstOrDefaultAsync(w => w.Id == request.WorkoutId && w.UserId == request.SharerId, cancellationToken);

            if (originalWorkout == null)
            {
                throw new KeyNotFoundException("Workout not found or you don't have permission to share it.");
            }

            var sharedWorkout = new Workout
            {
                Name = $"{originalWorkout.Name} (Udostępniony)",
                UserId = request.FriendId,
                IsCompleted = false, // Share as a plan template
                IsSharedPending = true, // Wait for approval
                WorkoutDate = DateTime.UtcNow,
                DurationMinutes = originalWorkout.DurationMinutes,
                BackgroundImageUrl = originalWorkout.BackgroundImageUrl,
                Notes = $"Udostępniono przez użytkownika o ID: {request.SharerId}",
                WorkoutExercises = new List<WorkoutExercise>()
            };

            foreach (var origEx in originalWorkout.WorkoutExercises)
            {
                var sharedEx = new WorkoutExercise
                {
                    ExerciseId = origEx.ExerciseId,
                    Order = origEx.Order,
                    ExerciseSets = new List<ExerciseSet>()
                };

                foreach (var origSet in origEx.ExerciseSets)
                {
                    sharedEx.ExerciseSets.Add(new ExerciseSet
                    {
                        SetNumber = origSet.SetNumber,
                        Reps = origSet.Reps,
                        TargetWeight = origSet.TargetWeight,
                        RestSeconds = origSet.RestSeconds,
                        Notes = origSet.Notes,
                        Weight = 0 // Reset actual weight for the new user
                    });
                }

                sharedWorkout.WorkoutExercises.Add(sharedEx);
            }

            context.Workouts.Add(sharedWorkout);
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
