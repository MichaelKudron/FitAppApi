using Fit.Application.Interfaces;
using Fit.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Fit.Application.Friendships.Commands.RejectFriendRequest
{
    public class RejectFriendRequestCommandHandler(IFitDbContext context) : IRequestHandler<RejectFriendRequestCommand>
    {
        public async Task Handle(RejectFriendRequestCommand request, CancellationToken cancellationToken)
        {
            var friendship = await context.Friendships
                .FirstOrDefaultAsync(f => f.Id == request.FriendshipId, cancellationToken);

            if (friendship == null)
            {
                throw new InvalidOperationException("Friendship request not found");
            }

            if (friendship.AddresseeId != request.UserId)
            {
                throw new UnauthorizedAccessException("You can only reject requests sent to you");
            }

            friendship.Status = FriendshipStatus.Rejected;
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
