using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fit.Application.ExerciseSets.Commands.CreateExerciseSet
{
    public class CreateExerciseSetCommand : IRequest
    {
        public int Id { get; set; }
        public int SetNumber { get; set; }
        public int Reps { get; set; }
        public decimal Weight { get; set; } // w kg
        public int RestSeconds { get; set; }
        public string Notes { get; set; }

        // Relacje
        public List<int> WorkoutExerciseIds { get; set; }

    }
}
