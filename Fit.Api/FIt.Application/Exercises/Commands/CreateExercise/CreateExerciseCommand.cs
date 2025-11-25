using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fit.Application.Exercises.Commands.CreateExercise
{
    public class CreateExerciseCommand : IRequest
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string DifficultyLevel { get; set; } // Beginner, Intermediate, Advanced
        public string EquipmentRequired { get; set; }
        public string Instructions { get; set; }

        public int MuscleGroupId { get; set; }
        public List<int> ExercisesIds { get; set; }
    }
}
