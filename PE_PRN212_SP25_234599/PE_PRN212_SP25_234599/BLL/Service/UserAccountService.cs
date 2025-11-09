using BLL.Abtraction;
using DAL.Abtraction;
using DAL.Entities;
using DAL.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Service
{
    public class UserAccountService : IUserAccountService
    {
            private readonly IUserAccountRepository _repo;

            public UserAccountService()
            {
                _repo = new UserAccountRepository();
            }

            public async Task<UserAccount> LoginAsync(string email, string password)
            {
                var user = await _repo.LoginAsync(email, password);

                if (user == null)
                {
                    throw new DirectoryNotFoundException("Invalid email or password");
                }

                return user;
            }
    }
}
