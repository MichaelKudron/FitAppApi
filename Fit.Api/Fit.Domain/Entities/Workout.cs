using Fit.Domain.Entities;

public class Workout
{
    public int Id { get; set; }
    public string Name { get; set; }
    public DateTime WorkoutDate { get; set; }
    public string Notes { get; set; }
    public int DurationMinutes { get; set; }

    // Relacje
    public int UserId { get; set; }
    public User User { get; set; }

    public ICollection<WorkoutExercise> WorkoutExercises { get; set; }

    //klucz obcy do trainig plan
    public int? TrainingPlanId { get; set; }
    public TrainingPlan TrainingPlan { get; set; }
}