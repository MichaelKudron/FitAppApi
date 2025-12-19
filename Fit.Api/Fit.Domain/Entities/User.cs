using Fit.Domain.Enums;

namespace Fit.Domain.Entities
{
    public class User
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string PasswordHash { get; set; }
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpires { get; set; }
        public Gender Gender { get; set; }
        public bool IsEmailConfirmed { get; set; }
        public bool Visibility { get; set; }
        public string? AvatarUrl { get; set; }

        public DateOnly DateOfBirth { get; set; }
        public DateTime CreatedAt { get; set; }

        public DateTime LastLogin { get; set; }

    }
}
