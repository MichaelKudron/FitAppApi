using Fit.Domain.Interfaces;
using Fit.Infrastructure.Persistance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fit.Infrastucture.Repositories
{
    internal class ExcerciseRepository(FitDbContext dbContext) : IExcerciseRepository
    {
        public async Task CreateAsync(Exercise exercise)
        {
            dbContext.Exercises.Add(exercise);
            await dbContext.SaveChangesAsync();
        }
    }
}
