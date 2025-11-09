using DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories
{
    public class SystemUserRepository
    {
        private readonly Sp25PlantInventoryDbContext _dbContext;

        public SystemUserRepository()
        {
            _dbContext = new Sp25PlantInventoryDbContext();
        }

        public async Task<SystemUser?> LoginAsync(string email , string password)
        {
            var user = await  _dbContext.SystemUsers
                .FirstOrDefaultAsync(x => x.UserEmail == email && x.UserPassword == password);
            return user;
        }
    }
}
