using MediatR;

namespace Fit.Application.Workouts.Commands.ShareWorkoutPlan
{
    public class ShareWorkoutPlanCommand : IRequest
    {
        public int WorkoutId { get; set; }
        public Guid FriendId { get; set; }
        public Guid SharerId { get; set; }
    }
}
