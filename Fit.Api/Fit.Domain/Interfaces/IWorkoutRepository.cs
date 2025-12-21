using Fit.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Fit.Domain.Interfaces
{
    public interface IWorkoutRepository
    {
        Task CreateAsync(Workout workout);
        // Pobieranie po UserId
        Task<IEnumerable<Workout>> GetByUserIdAsync(Guid userId, DateTime? startDate, DateTime? endDate, bool? isCompleted, CancellationToken cancellationToken);
    }
}