using Fit.Domain.Entities;
using System.Collections.Generic;
namespace Fit.Domain.Entities
{
    public class Exercise
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string DifficultyLevel { get; set; } // Beginner, Intermediate, Advanced
        public string EquipmentRequired { get; set; }
        public string Instructions { get; set; }

        // Relacje
        public int MuscleGroupId { get; set; }
        public MuscleGroup MuscleGroup { get; set; }

        public ICollection<WorkoutExercise> WorkoutExercises { get; set; }
        public ICollection<ExerciseSet> ExerciseSets { get; set; }
    }
}