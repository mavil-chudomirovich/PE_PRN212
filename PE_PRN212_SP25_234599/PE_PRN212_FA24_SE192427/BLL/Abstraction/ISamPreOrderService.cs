using DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Abstraction
{
    public interface ISamPreOrderService
    {
        Task AddAsync(string? productId, string? preOrderNo, string? DepositAmount, string? totalAmount, string? CustomerName, string? CustomerAddress, string? CustomerPhone, string? status, string? createdAt, string? updatedAt);
        Task DeleteAsync(int id);
        Task<IEnumerable<SamPreOrder>> GetAllAsync();
        Task<IEnumerable<SamPreOrder>> SearchAsync(string key);
        Task UpdateAsync(string id, string? productId, string? preOrderNo, string? DepositAmount, string? totalAmount, string? CustomerName, string? CustomerAddress, string? CustomerPhone, string? status, string? createdAt, string? updatedAt);
    }
}
