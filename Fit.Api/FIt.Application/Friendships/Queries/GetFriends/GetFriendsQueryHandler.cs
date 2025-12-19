using Fit.Application.Friendships.DTOs;
using Fit.Application.Interfaces;
using Fit.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Fit.Application.Friendships.Queries.GetFriends
{
    public class GetFriendsQueryHandler(IFitDbContext context) 
        : IRequestHandler<GetFriendsQuery, IEnumerable<FriendDto>>
    {
        public async Task<IEnumerable<FriendDto>> Handle(GetFriendsQuery request, CancellationToken cancellationToken)
        {
            var friendships = await context.Friendships
                .Include(f => f.Requester)
                .Include(f => f.Addressee)
                .Where(f => f.Status == FriendshipStatus.Accepted &&
                           (f.RequesterId == request.UserId || f.AddresseeId == request.UserId))
                .ToListAsync(cancellationToken);

            return friendships.Select(f =>
            {
                var friend = f.RequesterId == request.UserId ? f.Addressee : f.Requester;
                return new FriendDto
                {
                    UserId = friend.Id,
                    Name = friend.Name,
                    Email = friend.Email,
                    FriendsSince = f.AcceptedAt ?? f.CreatedAt,
                    AvatarUrl = friend.AvatarUrl
                };
            });
        }
    }
}
