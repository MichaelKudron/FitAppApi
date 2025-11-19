using Fit.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fit.Domain.Repositories
{
    public interface IAccountRepository
    {
         Task AddUser(User user);
         Task<bool> IsEmailUsed(string email);
         Task<bool> IsPhoneNumberUsed(string phoneNumber);
    }
}
