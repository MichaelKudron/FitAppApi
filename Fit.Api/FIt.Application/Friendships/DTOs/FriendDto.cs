namespace Fit.Application.Friendships.DTOs
{
    public class FriendDto
    {
        public Guid UserId { get; set; }
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public DateTime FriendsSince { get; set; }
        public string? AvatarUrl { get; set; }
    }
}
