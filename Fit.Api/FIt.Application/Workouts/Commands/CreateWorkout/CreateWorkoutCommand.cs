using Fit.Domain.Constant;
using MediatR;

namespace Fit.Application.Workouts.Commands.CreateWorkout
{
    public class CreateWorkoutCommand : IRequest<int>
    {
        public string Name { get; set; }
        public Guid UserId { get; set; }

        public List<CreateWorkoutExerciseDto> Exercises { get; set; }
    }

    public class CreateWorkoutExerciseDto
    {
        public int ExerciseId { get; set; }
        public int Sets { get; set; }
        public int Reps { get; set; }
        public int RestSeconds { get; set; }
        public string Notes { get; set; }
    }
}