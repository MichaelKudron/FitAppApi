using MediatR;

namespace Fit.Application.Friendships.Commands.SendFriendRequest
{
    public class SendFriendRequestCommand : IRequest
    {
        public Guid AddresseeId { get; set; }
        public Guid RequesterId { get; set; } // Set by controller from JWT
    }
}
