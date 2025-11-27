using Fit.Application.Exercises.Commands.CreateExercise;
using Fit.Domain.Entities;
using Fit.Domain.Interfaces;
using MediatR;


namespace Fit.Application.ExerciseSets.Commands.CreateExerciseSet
{
    internal class CreateExerciseSetCommandHandler(IExerciseSetRepository exerciseSetRepository) : IRequestHandler<CreateExerciseSetCommand>
    {
        public async Task Handle(CreateExerciseSetCommand request, CancellationToken cancellationToken)
        {
            var exerciseSet = new ExerciseSet
            {
                SetNumber = request.SetNumber,
                Reps = request.Reps,
                Weight = request.Weight,
                RestSeconds = request.RestSeconds,
                Notes = request.Notes
            };
            await exerciseSetRepository.CreateAsync(exerciseSet);
        }
    }
}
