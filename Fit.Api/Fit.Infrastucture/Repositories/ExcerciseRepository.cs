using Fit.Domain.Entities;
using Fit.Domain.Interfaces;
using Fit.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Fit.Infrastucture.Repositories
{
    public class ExcerciseRepository(FitDbContext dbContext) : IExcerciseRepository
    {
        public async Task CreateAsync(Exercise exercise)
        {
            dbContext.Exercises.Add(exercise);
            await dbContext.SaveChangesAsync();
        }
        public async Task<Exercise?> GetExerciseById(int Id, CancellationToken cancellationToken)
        => await dbContext.Exercises.FirstOrDefaultAsync(e => e.Id == Id, cancellationToken);

    }
}
