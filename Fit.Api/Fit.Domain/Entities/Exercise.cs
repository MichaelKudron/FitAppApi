using Fit.Domain.Enums.Constant;
namespace Fit.Domain.Entities
{
    public class Exercise
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DifficultyLevel DifficultyLevel { get; set; }
        public string EquipmentRequired { get; set; }
        public string Instructions { get; set; }

        // Relacje
        public int MuscleGroupId { get; set; }
        public MuscleGroup MuscleGroup { get; set; }

        public ICollection<WorkoutExercise> WorkoutExercises { get; set; }
        //public ICollection<ExerciseSet> ExerciseSets { get; set; }
    }
}