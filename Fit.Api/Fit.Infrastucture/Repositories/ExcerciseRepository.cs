using Fit.Domain.Entities;
using Fit.Domain.Interfaces;
using Fit.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore; 
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Fit.Infrastucture.Repositories
{
    public class ExcerciseRepository(FitDbContext dbContext) : IExcerciseRepository
    {
        public async Task CreateAsync(Exercise exercise)
        {
            await dbContext.Exercises.AddAsync(exercise);
            await dbContext.SaveChangesAsync();
        }

        public async Task<Exercise?> GetExerciseById(int id, CancellationToken cancellationToken)
        {
            return await dbContext.Exercises.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }


        public async Task<IEnumerable<Exercise>> GetAllAsync(CancellationToken cancellationToken)
        {
            return await dbContext.Exercises
                .AsNoTracking() 
                .ToListAsync(cancellationToken);
        }
    }
}