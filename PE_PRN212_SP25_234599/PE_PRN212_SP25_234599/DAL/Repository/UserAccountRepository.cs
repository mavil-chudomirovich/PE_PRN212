using DAL.Abtraction;
using DAL.AppDbContext;
using DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repository
{
    public class UserAccountRepository : IUserAccountRepository
    {

        private readonly ISp25researchDbContext _dbContext;

        public UserAccountRepository()
        {
            _dbContext = new Sp25researchDbContext();
        }

        public async Task<UserAccount?> LoginAsync(string email, string password)
        {
            var user = await _dbContext.UserAccounts
                .FirstOrDefaultAsync(x => x.Email == email && x.Password == password);

            return user;
        }

    }
}
