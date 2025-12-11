using Fit.Application.Exercises.DTOs;
using MediatR;

namespace Fit.Application.Exercises.Queries.GetAllExercises
{
    public class GetAllExercisesQuery : IRequest<IEnumerable<ExerciseDto>>
    {
        public string search { get; set; } = "";

        public int? muscleGroupId { get; set; }

        public int page { get; set; } = 1;

        public int pageSize { get; set; }

    }
}
