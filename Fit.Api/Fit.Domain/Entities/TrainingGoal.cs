using Fit.Domain.Entities;
using System.Collections.Generic;

public class TrainingGoal
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }

    public ICollection<UserGoal> UserGoals { get; set; } //cwel moze byc wybrany przez wiecej niz jednego usera
}