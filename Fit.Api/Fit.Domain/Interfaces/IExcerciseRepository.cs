using Fit.Domain.Entities;

namespace Fit.Domain.Interfaces
{
    public interface IExcerciseRepository
    {
        Task CreateAsync(Exercise exercise);
        Task<Exercise?> GetExerciseById(int id, CancellationToken cancellationToken);
    }

}
