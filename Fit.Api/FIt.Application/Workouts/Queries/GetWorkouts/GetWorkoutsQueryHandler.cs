using Fit.Application.Workouts.DTOs;
using Fit.Domain.Interfaces;
using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Fit.Application.Workouts.Queries.GetWorkouts
{
    public class GetWorkoutsQueryHandler(IWorkoutRepository workoutRepository)
        : IRequestHandler<GetWorkoutsQuery, IEnumerable<WorkoutDto>>
    {
        public async Task<IEnumerable<WorkoutDto>> Handle(GetWorkoutsQuery request, CancellationToken cancellationToken)
        {
            var workouts = await workoutRepository.GetByUserIdAsync(request.UserId, cancellationToken);

            if (workouts == null) return new List<WorkoutDto>();

            return workouts.Select(w => new WorkoutDto
            {
                Id = w.Id,
                Name = w.Name ?? "Bez nazwy",
                Date = w.WorkoutDate,
                ExercisesCount = w.WorkoutExercises?.Count ?? 0
            });
        }
    }
}