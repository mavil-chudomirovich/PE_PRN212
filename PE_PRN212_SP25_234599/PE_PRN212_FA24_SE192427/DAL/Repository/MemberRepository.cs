using DAL.Abstraction;
using DAL.AppDbContextr;
using DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repository
{
    public class MemberRepository : IMemberRepository
    {

        private readonly ISamStoreContext _dbContext;

        public MemberRepository()
        {
            _dbContext = new SamStoreContext();
        }

        public async Task<Member?> LoginAsync(string email, string password)
        {
            var user = await _dbContext.Members
                .FirstOrDefaultAsync(x => x.Email == email && x.Password == password);

            return user;
        }

    }
}
