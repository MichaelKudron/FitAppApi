using System;

namespace Fit.Application.Users.DTOs
{
    public class UserProfileDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Gender { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool Visibility { get; set; }
        public string? AvatarUrl { get; set; }
    }
}
