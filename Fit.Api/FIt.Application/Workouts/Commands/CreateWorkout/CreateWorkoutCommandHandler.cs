using Fit.Domain.Entities;
using Fit.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fit.Application.Workouts.Commands.CreateWorkout
{
    public class CreateWorkoutCommandHandler(IWorkoutRepository workoutRepository) : IRequestHandler<CreateWorkoutCommand, int>
    {
        public async Task<int> Handle(CreateWorkoutCommand request, CancellationToken cancellationToken)
        {
            var workout = new Workout
            {
                Name = request.Name,
                UserId = request.UserId,
                WorkoutExercises = new List<WorkoutExercise>()
            };

            foreach (var dto in request.Exercises)
            {
                var workoutExercise = new WorkoutExercise
                {
                    ExerciseId = dto.ExerciseId,             
                    ExerciseSets = new List<ExerciseSet>()
                };

                for (int i = 1; i <= dto.Sets; i++)
                {
                    workoutExercise.ExerciseSets.Add(new ExerciseSet
                    {
                        SetNumber = i,
                        Reps = dto.Reps,
                        RestSeconds = dto.RestSeconds,
                        Notes = dto.Notes,
                        Weight = 0
                    });
                }

                workout.WorkoutExercises.Add(workoutExercise);
            }

            await workoutRepository.CreateAsync(workout);
            return workout.Id;
        }
    }
}