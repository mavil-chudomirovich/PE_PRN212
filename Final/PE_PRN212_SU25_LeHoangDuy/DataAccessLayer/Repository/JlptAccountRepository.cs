using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repository
{
    public class JlptAccountRepository
    {

        private readonly Su25jlptmockTestDbContext _dbContext;

        public JlptAccountRepository()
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
