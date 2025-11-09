using DAL.Abstraction;
using DAL.AppDbContextr;
using DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repository
{


    public class SamPreOrderRepository : ISamPreOrderRepository
    {


        private readonly ISamStoreContext _dbContext;

        public SamPreOrderRepository()
        {
            _dbContext = new SamStoreContext();
        }

        public async Task<IEnumerable<SamPreOrder>> GetAllAsync()
        {
            return await _dbContext.SamPreOrders
                .Include(i => i.Product)
                .ToListAsync();
        }

        public async Task<IEnumerable<SamPreOrder>> SearchAsync(string key)
        {
            return await _dbContext.SamPreOrders
                .Include(i => i.Product)
                .Where(i => i.PreOrderNo.ToLower().Contains(key.ToLower()) || i.CustomerPhone.ToLower().Contains(key.ToLower())
                ).ToListAsync();

        }

        public async Task DeleteAsync(int id)
        {
            var itemInDb = await _dbContext.SamPreOrders.FindAsync(id);
            if (itemInDb != null)
            {
                _dbContext.SamPreOrders.Remove(itemInDb);
                await _dbContext.SaveChangeAsync();
            }
        }

        public async Task UpdateAsync(SamPreOrder SamPreOrder)
        {
            var itemInDb = await _dbContext.SamPreOrders.FindAsync(SamPreOrder.PreOrderId)
                ?? throw new DirectoryNotFoundException("SamPreOrder Not Found");

            itemInDb.PreOrderNo = SamPreOrder.PreOrderNo;
            itemInDb.DepositAmount = SamPreOrder.DepositAmount;
            itemInDb.TotalAmount = SamPreOrder.TotalAmount;
            itemInDb.CustomerPhone = SamPreOrder.CustomerPhone;
            itemInDb.CustomerName = SamPreOrder.CustomerName;
            itemInDb.CustomerAddress = SamPreOrder.CustomerAddress;
            itemInDb.Status = SamPreOrder.Status;
            itemInDb.CreatedAt = SamPreOrder.CreatedAt;
            itemInDb.UpdatedAt = SamPreOrder.UpdatedAt;
            itemInDb.ProductId = SamPreOrder.ProductId;

            await _dbContext.SaveChangeAsync();
        }

        public async Task AddAsync(SamPreOrder SamPreOrder)
        {
            await _dbContext.SamPreOrders.AddAsync(SamPreOrder);
            await _dbContext.SaveChangeAsync();
        }

    }

}
