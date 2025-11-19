using Fit.Domain.Entities;
using Fit.Domain.Repositories;
using FIt.Application.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fit.Infrastucture.Repositories
{
    public class AccountRepository(IFitDbContext fitDbContext) : IAccountRepository
    {
        private readonly IFitDbContext _fitDbContext = fitDbContext;

        public async Task AddUser(User user)
        {
            _fitDbContext.Users.Add(user);
            await _fitDbContext.SaveChangesAsync();
        }
        public async Task<bool> IsEmailUsed(string email)
        => await _fitDbContext.Users.AnyAsync(x=>x.Email == email);
        public async Task<bool> IsPhoneNumberUsed(string phoneNumber)
        => await _fitDbContext.Users.AnyAsync(x=>x.PhoneNumber == phoneNumber); 
    }
}
