using Fit.Domain.Interfaces;
using MediatR;

namespace Fit.Application.Workouts.Commands.AcceptSharedPlan
{
    public class AcceptSharedPlanCommandHandler(IWorkoutRepository workoutRepository) : IRequestHandler<AcceptSharedPlanCommand>
    {
        public async Task Handle(AcceptSharedPlanCommand request, CancellationToken cancellationToken)
        {
            var workout = await workoutRepository.GetByIdAsync(request.WorkoutId, cancellationToken);

            if (workout == null || workout.UserId != request.UserId)
            {
                throw new KeyNotFoundException("Plan not found or access denied.");
            }

            workout.IsSharedPending = false;
            await workoutRepository.UpdateAsync(workout, cancellationToken);
        }
    }
}
