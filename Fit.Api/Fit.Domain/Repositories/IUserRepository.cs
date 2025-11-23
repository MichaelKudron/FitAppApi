using Fit.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fit.Domain.Repositories
{
    public interface IUserRepository
    {
         Task AddUser(User user, CancellationToken cancellationToken);
         Task<bool> IsEmailUsedAsync(string email);
         Task<bool> IsPhoneNumberUsedAsync(string phoneNumber);
         Task<User> GetUSerByEmailAsync(string email);
         Task SaveChangesAsync(CancellationToken cancellationToken);
    }
}
