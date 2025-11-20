using Fit.Domain.Entities;
using System.Collections.Generic;

public class UserGoal
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int GoalId { get; set; }
    public DateTime SetDate { get; set; }
    public DateTime? TargetDate { get; set; } //opcjonalna data osiągnięcia celu

    //relacje zapraszam na kolacje
    public User User { get; set; }
    public TrainingGoal Goal { get; set; }
}