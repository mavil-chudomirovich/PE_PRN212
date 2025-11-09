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
    public class SamProductRepository : ISamProductRepository
    {
        private readonly ISamStoreContext _dbContext;

        public SamProductRepository()
        {
            _dbContext = new SamStoreContext();
        }

        public async Task<IEnumerable<SamProduct>> GetAllAsync()
        {
            return await _dbContext.SamProducts
                .ToListAsync();
        }
    }
}
