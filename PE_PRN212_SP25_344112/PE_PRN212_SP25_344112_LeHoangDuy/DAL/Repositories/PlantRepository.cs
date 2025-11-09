using DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories
{
    public class PlantRepository
    {
        private readonly Sp25PlantInventoryDbContext _dbContext;

        public PlantRepository()
        {
            _dbContext = new Sp25PlantInventoryDbContext();
        }
        public async Task<IEnumerable<Plant>> GetAllAsync()
        {
           return await _dbContext.Plants.ToListAsync();
        }
    }
}
