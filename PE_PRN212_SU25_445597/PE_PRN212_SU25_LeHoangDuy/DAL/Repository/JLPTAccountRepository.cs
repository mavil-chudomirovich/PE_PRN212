using DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repository
{

        public class JLPTAccountRepository 
        {

            private readonly Su25jlptmockTestDbContext _dbContext;

            public JLPTAccountRepository()
            {
                _dbContext = new Su25jlptmockTestDbContext();
            }

            public async Task<Jlptaccount?> LoginAsync(string email, string password)
            {
                var user = await _dbContext.Jlptaccounts
                    .FirstOrDefaultAsync(x => x.Email == email && x.Password == password);
                return user;
            }

        }
}
