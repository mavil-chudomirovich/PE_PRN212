using DAL.Entities;
using DAL.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Service
{
    public class JLPTAccountService
    {

            private readonly JLPTAccountRepository _repo;

            public JLPTAccountService()
            {
                _repo = new JLPTAccountRepository();
            }

            public async Task<Jlptaccount> LoginAsync(string email, string password)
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
