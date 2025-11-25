using Fit.Domain.Interfaces;
using MediatR;
using Fit.Domain.Entities;


namespace Fit.Application.MuscleGroups.Commands.CreateMuscleGroup
{
    internal class CreateMuscleGroupCommandHandler(IMuscleGroupRepository muscleGroupRepository) : IRequestHandler<CreateMuscleGroupCommand>
    {
        public async Task Handle(CreateMuscleGroupCommand request, CancellationToken cancellationToken)
        {
            var muscleGroup = new MuscleGroup
            {
                Name = request.Name,
                Description = request.Description
            };
            await muscleGroupRepository.CreateAsync(muscleGroup);
        }
    }
}
