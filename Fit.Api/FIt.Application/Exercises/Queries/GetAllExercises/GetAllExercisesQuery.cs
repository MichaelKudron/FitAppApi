using Fit.Application.Exercises.DTOs;
using MediatR;
using System.Collections.Generic;

namespace Fit.Application.Exercises.Queries.GetAllExercises
{
    public class GetAllExercisesQuery : IRequest<IEnumerable<ExerciseDto>> { }
}