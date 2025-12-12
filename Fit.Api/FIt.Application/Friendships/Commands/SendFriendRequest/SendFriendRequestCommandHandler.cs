using Fit.Application.Interfaces;
using Fit.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Fit.Application.Friendships.Commands.SendFriendRequest
{
    public class SendFriendRequestCommandHandler(IFitDbContext context) : IRequestHandler<SendFriendRequestCommand>
    {
        public async Task Handle(SendFriendRequestCommand request, CancellationToken cancellationToken)
        {
            // Check if friendship already exists
            var existing = await context.Friendships
                .FirstOrDefaultAsync(f =>
                    (f.RequesterId == request.RequesterId && f.AddresseeId == request.AddresseeId) ||
                    (f.RequesterId == request.AddresseeId && f.AddresseeId == request.RequesterId),
                    cancellationToken);

            if (existing != null)
            {
                throw new InvalidOperationException("Friendship already exists or pending");
            }

            var friendship = new Friendship
            {
                RequesterId = request.RequesterId,
                AddresseeId = request.AddresseeId,
                Status = FriendshipStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            context.Friendships.Add(friendship);
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
