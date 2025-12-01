using Fit.Domain.Entities;
using Fit.Domain.Interfaces;
using Fit.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Fit.Infrastructure.Repositories
{
    public class WorkoutRepository(FitDbContext dbContext) : IWorkoutRepository
    {
        public async Task CreateAsync(Workout workout)
        {
            await dbContext.Workouts.AddAsync(workout);
            await dbContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<Workout>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken)
        {
            return await dbContext.Workouts
                .Where(w => w.UserId == userId)
                .Include(w => w.WorkoutExercises)
                .OrderByDescending(w => w.WorkoutDate)
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }
    }
}