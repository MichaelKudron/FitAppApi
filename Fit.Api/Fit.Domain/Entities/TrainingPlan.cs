using Fit.Domain.Entities;
using System.Collections.Generic;

public class TrainingPlan
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public int DurationWeeks { get; set; }
    public bool IsTemplate { get; set; } = false;
    public ICollection<Workout> Workouts { get; set; } //plan ma wiele treningow
}