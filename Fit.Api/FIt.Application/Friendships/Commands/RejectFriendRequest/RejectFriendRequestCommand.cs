using MediatR;

namespace Fit.Application.Friendships.Commands.RejectFriendRequest
{
    public class RejectFriendRequestCommand : IRequest
    {
        public int FriendshipId { get; set; }
        public Guid UserId { get; set; } // Set by controller from JWT
    }
}
