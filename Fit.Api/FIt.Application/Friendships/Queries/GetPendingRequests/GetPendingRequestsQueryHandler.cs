using Fit.Application.Friendships.DTOs;
using Fit.Application.Interfaces;
using Fit.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Fit.Application.Friendships.Queries.GetPendingRequests
{
    public class GetPendingRequestsQueryHandler(IFitDbContext context) 
        : IRequestHandler<GetPendingRequestsQuery, IEnumerable<PendingRequestDto>>
    {
        public async Task<IEnumerable<PendingRequestDto>> Handle(GetPendingRequestsQuery request, CancellationToken cancellationToken)
        {
            var pendingRequests = await context.Friendships
                .Include(f => f.Requester)
                .Include(f => f.Addressee)
                .Where(f => f.Status == FriendshipStatus.Pending &&
                           (f.RequesterId == request.UserId || f.AddresseeId == request.UserId))
                .ToListAsync(cancellationToken);

            return pendingRequests.Select(f =>
            {
                var isIncoming = f.AddresseeId == request.UserId;
                var otherUser = isIncoming ? f.Requester : f.Addressee;

                return new PendingRequestDto
                {
                    FriendshipId = f.Id,
                    UserId = otherUser.Id,
                    Name = otherUser.Name,
                    Email = otherUser.Email,
                    RequestDate = f.CreatedAt,
                    IsIncoming = isIncoming,
                    AvatarUrl = otherUser.AvatarUrl
                };
            });
        }
    }
}
