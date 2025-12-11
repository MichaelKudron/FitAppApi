using Fit.Application.Exercises.DTOs;
using Fit.Domain.Interfaces;
using MediatR;

namespace Fit.Application.Exercises.Queries.GetAllExercises
{
    public class GetAllExercisesQueryHandler(IExcerciseRepository excerciseRepository)
        : IRequestHandler<GetAllExercisesQuery, IEnumerable<ExerciseDto>>
    {
        public async Task<IEnumerable<ExerciseDto>> Handle(GetAllExercisesQuery request, CancellationToken cancellationToken)
        {
            var exercises = await excerciseRepository.GetAllAsync(request.search, request.muscleGroupId, request.page, request.pageSize, cancellationToken);


            if (exercises == null) return new List<ExerciseDto>();

            return exercises.Select(e => new ExerciseDto
            {
                Id = e.Id,
                Name = e.Name,
                Description = e.Description ?? "",
                DifficultyLevel = e.DifficultyLevel,

                MuscleGroupId = e.MuscleGroupId,
                EquipmentRequired = e.EquipmentRequired ?? "Standard"
            });
        }
    }
}