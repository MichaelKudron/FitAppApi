using Fit.Domain.Entities;

namespace Fit.Application.Friendships.DTOs
{
    public class PendingRequestDto
    {
        public int FriendshipId { get; set; }
        public Guid UserId { get; set; }
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public DateTime RequestDate { get; set; }
        public bool IsIncoming { get; set; } // true if you received it, false if you sent it
        public string? AvatarUrl { get; set; }
    }
}
