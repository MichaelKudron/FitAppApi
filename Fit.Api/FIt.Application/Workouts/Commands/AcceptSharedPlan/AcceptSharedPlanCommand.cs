using MediatR;

namespace Fit.Application.Workouts.Commands.AcceptSharedPlan
{
    public class AcceptSharedPlanCommand : IRequest
    {
        public int WorkoutId { get; set; }
        public Guid UserId { get; set; }
    }
}
