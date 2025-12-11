using MediatR;

namespace Fit.Application.Friendships.Commands.AcceptFriendRequest
{
    public class AcceptFriendRequestCommand : IRequest
    {
        public int FriendshipId { get; set; }
        public Guid UserId { get; set; } // Set by controller from JWT (must be addressee)
    }
}
