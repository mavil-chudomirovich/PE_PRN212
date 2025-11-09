using DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Abstraction
{
    public interface IMemberService
    {
        Task<Member> LoginAsync(string email, string password);
    }
}
