using BLL.Abstraction;
using DAL.Abstraction;
using DAL.Entities;
using DAL.Repository;

namespace BLL.Service
{
    public class MemberService : IMemberService
    {

            private readonly IMemberRepository _repo;

            public MemberService()
            {
                _repo = new MemberRepository();
            }

            public async Task<Member> LoginAsync(string email, string password)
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
