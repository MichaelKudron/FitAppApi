using Fit.Domain.Entities;
using Fit.Domain.Interfaces;
using Fit.Infrastructure.Persistance;

namespace Fit.Infrastucture.Repositories
{
    public class ExcerciseRepository(FitDbContext dbContext) : IExcerciseRepository
    {
        public async Task CreateAsync(Exercise exercise)
        {
            dbContext.Exercises.Add(exercise);
            await dbContext.SaveChangesAsync();
        }
    }
}
