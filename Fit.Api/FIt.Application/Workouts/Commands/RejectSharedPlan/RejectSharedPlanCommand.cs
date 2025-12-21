using MediatR;

namespace Fit.Application.Workouts.Commands.RejectSharedPlan
{
    public class RejectSharedPlanCommand : IRequest
    {
        public int WorkoutId { get; set; }
        public Guid UserId { get; set; }
    }
}
