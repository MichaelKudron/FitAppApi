using Fit.Domain.Interfaces;
using MediatR;

namespace Fit.Application.Workouts.Commands.RejectSharedPlan
{
    public class RejectSharedPlanCommandHandler(IWorkoutRepository workoutRepository) : IRequestHandler<RejectSharedPlanCommand>
    {
        public async Task Handle(RejectSharedPlanCommand request, CancellationToken cancellationToken)
        {
            var workout = await workoutRepository.GetByIdAsync(request.WorkoutId, cancellationToken);

            if (workout == null || workout.UserId != request.UserId)
            {
                throw new KeyNotFoundException("Plan not found or access denied.");
            }

            if (!workout.IsSharedPending)
            {
                throw new InvalidOperationException("This plan is not pending.");
            }

            await workoutRepository.DeleteAsync(workout.Id, cancellationToken);
        }
    }
}
