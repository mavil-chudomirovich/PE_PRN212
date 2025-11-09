using DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories
{
    public class InventoryRepository
    {
        private readonly Sp25PlantInventoryDbContext _dbContext;

        public InventoryRepository()
        {
            _dbContext = new Sp25PlantInventoryDbContext();
        }

        public async Task<IEnumerable<Inventory>> GetAllAsync()
        {
            return await _dbContext.Inventories
                .Include(i => i.Plant)
                .ToListAsync();
        }

        public async Task<IEnumerable<Inventory>> SearchAsync(string key)
        {
            return await _dbContext.Inventories
                .Include(i => i.Plant)
                .Where(i => i.Supplier.ToLower().Contains(key.ToLower())
                || (i.Plant != null ? i.Plant!.Name.ToLower().Contains(key.ToLower()) : false))
                .ToListAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var itemInDb = await _dbContext.Inventories.FindAsync(id);
            if(itemInDb != null)
            {
                _dbContext.Remove(itemInDb);
                await _dbContext.SaveChangesAsync();
            }
            
        }

        public async Task updateAsync(Inventory inventory)
        {
            var itemInDb = await _dbContext.Inventories.FindAsync(inventory.InventoryId)
                ?? throw new DirectoryNotFoundException("Invetory Not Found");
            itemInDb.Quantity = inventory.Quantity;
            itemInDb.Price = inventory.Price;
            itemInDb.ArrivalDate = inventory.ArrivalDate;
            itemInDb.ShelfLife = inventory.ShelfLife;
            itemInDb.Supplier = inventory.Supplier;
            itemInDb.PlantId = inventory.PlantId;

            await _dbContext.SaveChangesAsync();

        }

        public async Task AddAsync(Inventory inventorie)
        {
            await _dbContext.Inventories.AddAsync(inventorie);
            await _dbContext.SaveChangesAsync();
        }
    }
}
