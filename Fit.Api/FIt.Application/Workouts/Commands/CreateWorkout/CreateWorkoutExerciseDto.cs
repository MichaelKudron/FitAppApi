namespace Fit.Application.Workouts.Commands.CreateWorkout
{
    public class CreateWorkoutExerciseDto
    {
        public int ExerciseId { get; set; }
        public int Sets { get; set; }
        public int Reps { get; set; }
        public decimal? TargetWeight { get; set; }
        public int RestSeconds { get; set; }
        public string? Notes { get; set; }
    }
}
