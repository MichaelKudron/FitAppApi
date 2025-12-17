using Fit.Domain.Enums.Constant;

namespace Fit.Application.Exercises.DTOs
{
    public class ExerciseDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DifficultyLevel DifficultyLevel { get; set; }
        public string EquipmentRequired { get; set; }
        public string Instructions { get; set; }

        public int MuscleGroupId { get; set; }
    }
}
