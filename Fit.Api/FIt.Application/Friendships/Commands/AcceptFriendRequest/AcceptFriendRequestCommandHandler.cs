using Fit.Application.Interfaces;
using Fit.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Fit.Application.Friendships.Commands.AcceptFriendRequest
{
    public class AcceptFriendRequestCommandHandler(IFitDbContext context) : IRequestHandler<AcceptFriendRequestCommand>
    {
        public async Task Handle(AcceptFriendRequestCommand request, CancellationToken cancellationToken)
        {
            var friendship = await context.Friendships
                .FirstOrDefaultAsync(f => f.Id == request.FriendshipId, cancellationToken);

            if (friendship == null)
            {
                throw new InvalidOperationException("Friendship request not found");
            }

            if (friendship.AddresseeId != request.UserId)
            {
                throw new UnauthorizedAccessException("You can only accept requests sent to you");
            }

            if (friendship.Status != FriendshipStatus.Pending)
            {
                throw new InvalidOperationException("Request is not pending");
            }

            friendship.Status = FriendshipStatus.Accepted;
            friendship.AcceptedAt = DateTime.UtcNow;

            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
