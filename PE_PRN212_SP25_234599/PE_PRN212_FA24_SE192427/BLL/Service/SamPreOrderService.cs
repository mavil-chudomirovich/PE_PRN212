using BLL.Abstraction;
using DAL.Abstraction;
using DAL.Entities;
using DAL.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace BLL.Service
{
    public class SamPreOrderService : ISamPreOrderService
    {

        private readonly ISamPreOrderRepository _repo;

        public SamPreOrderService()
        {
            _repo = new SamPreOrderRepository();
        }

        public async Task<IEnumerable<SamPreOrder>> GetAllAsync()
        {
            return await _repo.GetAllAsync() ?? [];
        }

        public async Task<IEnumerable<SamPreOrder>> SearchAsync(string key)
        {
            return await _repo.SearchAsync(key) ?? [];
        }

        public async Task DeleteAsync(int id)
        {
            await _repo.DeleteAsync(id);
        }

        public async Task AddAsync(string? productId, string? preOrderNo, string? DepositAmount, string? totalAmount,
           string? CustomerName, string? CustomerAddress, string? CustomerPhone, string? status, string? createdAt, string? updatedAt)
        {
            if (string.IsNullOrEmpty(productId) || string.IsNullOrEmpty(preOrderNo) ||
                string.IsNullOrEmpty(DepositAmount) || string.IsNullOrEmpty(CustomerName) ||
                string.IsNullOrEmpty(CustomerAddress) || string.IsNullOrEmpty(CustomerPhone) || string.IsNullOrEmpty(createdAt) || string.IsNullOrEmpty(updatedAt))
            {
                throw new ArgumentException("All fields are required.");
            }

            if (!int.TryParse(DepositAmount, out var parsedDeposit))
                throw new ArgumentException("Invalid deposit format.");
            if (!int.TryParse(totalAmount, out var parsedTotalAmount))
                throw new ArgumentException("Invalid total amount format.");

            if (!DateTime.TryParse(createdAt, out var parsedCreateAt))
                throw new ArgumentException("Invalid created at format.");
            if (!DateTime.TryParse(updatedAt, out var parsedUpdateAt))
                throw new ArgumentException("Invalid update at format.");
            if(parsedCreateAt > parsedUpdateAt)
            {
                throw new ArgumentException("update at must be equals or greater than create at");
            }
            if (parsedCreateAt != DateTime.Now.Date)
            {
                throw new ArgumentException("create at must be to day");
            }
            if (!IsValidString(CustomerName))
                throw new ArgumentException("Invalid customer name format.");

            if (!int.TryParse(productId, out var parsedProductId))
                throw new ArgumentException("Invalid product ID format.");

            var SamPreOrders = await _repo.GetAllAsync();

            var SamPreOrder = new SamPreOrder
            {
                PreOrderNo = preOrderNo,
                DepositAmount = parsedDeposit,
                TotalAmount = parsedTotalAmount,
                CustomerName = CustomerName,
                CustomerAddress = CustomerAddress,
                CustomerPhone = CustomerPhone,
                Status = status,
                CreatedAt = parsedCreateAt,
                UpdatedAt = parsedUpdateAt,
                ProductId = parsedProductId
            };

            await _repo.AddAsync(SamPreOrder);
        }

        public async Task UpdateAsync(string id, string? productId, string? preOrderNo, string? DepositAmount, string? totalAmount,
           string? CustomerName, string? CustomerAddress, string? CustomerPhone, string? status, string? createdAt, string? updatedAt)
        {
            if (string.IsNullOrEmpty(productId) || string.IsNullOrEmpty(preOrderNo) ||
                string.IsNullOrEmpty(DepositAmount) || string.IsNullOrEmpty(CustomerName) ||
                string.IsNullOrEmpty(CustomerAddress) || string.IsNullOrEmpty(CustomerPhone) || string.IsNullOrEmpty(createdAt) || string.IsNullOrEmpty(updatedAt))
            {
                throw new ArgumentException("All fields are required.");
            }

            if (!int.TryParse(DepositAmount, out var parsedDeposit))
                throw new ArgumentException("Invalid deposit format.");
            if (!int.TryParse(totalAmount, out var parsedTotalAmount))
                throw new ArgumentException("Invalid total amount format.");

            if (!DateTime.TryParse(createdAt, out var parsedCreateAt))
                throw new ArgumentException("Invalid created at format.");
            if (!DateTime.TryParse(updatedAt, out var parsedUpdateAt))
                throw new ArgumentException("Invalid update at format.");
            if (parsedCreateAt > parsedUpdateAt)
            {
                throw new ArgumentException("update at must be equals or greater than create at");
            }
            if (parsedCreateAt != DateTime.Now.Date)
            {
                throw new ArgumentException("create at must be to day");
            }
            if (!IsValidString(CustomerName))
                throw new ArgumentException("Invalid customer name format.");

            if (!int.TryParse(productId, out var parsedProductId))
                throw new ArgumentException("Invalid product ID format.");
            if (!int.TryParse(id, out var parsedId))
                throw new ArgumentException("Invalid ID format.");

            var SamPreOrders = await _repo.GetAllAsync();

            var SamPreOrder = new SamPreOrder
            {
                PreOrderId = parsedId,
                PreOrderNo = preOrderNo,
                DepositAmount = parsedDeposit,
                TotalAmount = parsedTotalAmount,
                CustomerName = CustomerName,
                CustomerAddress = CustomerAddress,
                CustomerPhone = CustomerPhone,
                Status = status,
                CreatedAt = parsedCreateAt,
                UpdatedAt = parsedUpdateAt,
                ProductId = parsedProductId
            };

            await _repo.UpdateAsync(SamPreOrder);
        }

        private bool IsValidString(string _string)
        {
            if (string.IsNullOrWhiteSpace(_string))
                return false;

            if (_string.Length < 5 || _string.Length > 50)
                return false;

            if (!Regex.IsMatch(_string, @"^[A-Za-z0-9\s]+$"))
                return false;

            string[] words = _string.Split(" ", StringSplitOptions.RemoveEmptyEntries);

            foreach (var word in words)
            {
                char first = word[0];
                if (!char.IsUpper(first) && (first < '1' || first > '9'))
                    return false;
            }

            return true;
        }


    }
}
