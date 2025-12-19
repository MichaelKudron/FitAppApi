namespace Fit.Application.Activity.DTOs
{
    public class ActivityFeedItemDto
    {
        public Guid UserId { get; set; }
        public string UserName { get; set; } = default!;
        public string WorkoutName { get; set; } = default!;
        public DateTime WorkoutDate { get; set; }
        public decimal TotalVolume { get; set; }
        public int ExerciseCount { get; set; }
        public string? AvatarUrl { get; set; }
    }
}
