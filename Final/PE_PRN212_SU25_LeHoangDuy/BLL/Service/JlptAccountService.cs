using DataAccessLayer.Entities;
using DataAccessLayer.Repository;

namespace BLL.Service
{
    public class JlptAccountService
    {

        private readonly JlptAccountRepository _repo;

        public JlptAccountService()
        {
            _repo = new JlptAccountRepository();
        }

        public async Task<Jlptaccount> LoginAsync(string email, string password)
        {
            var user = await _repo.LoginAsync(email, password);

            if (user == null)
            {
                throw new DirectoryNotFoundException("Invalid Email or Password!");
            }

            return user;
        }


    }
}
