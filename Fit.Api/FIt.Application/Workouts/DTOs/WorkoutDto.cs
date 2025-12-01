using System;

namespace Fit.Application.Workouts.DTOs
{
    public class WorkoutDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime Date { get; set; }
        public int ExercisesCount { get; set; }
    }
}