using Fit.Domain.Enums.Constant;
using MediatR;

namespace Fit.Application.Exercises.Commands.CreateExercise
{
    public class CreateExerciseCommand : IRequest
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public DifficultyLevel DifficultyLevel { get; set; }
        public string EquipmentRequired { get; set; }
        public string Instructions { get; set; }

        public int MuscleGroupId { get; set; }
        public List<int> ExercisesIds { get; set; }
    }
}
