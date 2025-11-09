using DAL.Entities;
using DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Service
{
    public class SystemUserService
    {
        private readonly SystemUserRepository _repo;
        public SystemUserService()
        {
            _repo = new SystemUserRepository();
        }

        public async Task<SystemUser> LoginAsync(string email, string password) { 
            var user = await _repo.LoginAsync(email, password);
            if (user == null) {
                throw new DirectoryNotFoundException("Invalid email or password");
            }
            return user;
        }
    }
}
