using DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Abstraction
{
    public interface ISamPreOrderRepository
    {
        Task AddAsync(SamPreOrder SamPreOrder);
        Task DeleteAsync(int id);
        Task<IEnumerable<SamPreOrder>> GetAllAsync();
        Task<IEnumerable<SamPreOrder>> SearchAsync(string key);
        Task UpdateAsync(SamPreOrder SamPreOrder);
    }
}
