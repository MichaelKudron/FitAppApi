using Fit.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FIt.Application.Interfaces
{
    public interface IFitDbContext
    {
        DbSet<User> Users { get; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }

}
