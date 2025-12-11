using Fit.Application.Friendships.DTOs;
using MediatR;

namespace Fit.Application.Friendships.Queries.GetFriends
{
    public class GetFriendsQuery : IRequest<IEnumerable<FriendDto>>
    {
        public Guid UserId { get; set; }
    }
}
