using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fit.Application.MuscleGroups.Commands.CreateMuscleGroup
{
    public class CreateMuscleGroupCommand : IRequest
    {
        public string Name { get; set; } // Chest, Back, Legs, etc.
        public string Description { get; set; }

        public List<int> ExercisesIds { get; set; }
    }
}
