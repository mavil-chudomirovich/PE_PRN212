using DAL.Abtraction;
using DAL.AppDbContext;
using DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repository
{
    public class ResearcherRepository : IResearcherRepository
    {
        private readonly ISp25researchDbContext _dbContext;

        public ResearcherRepository()
        {
            _dbContext = new Sp25researchDbContext();
        }

        public async Task<IEnumerable<Researcher>> GetAllAsync()
        {
            return await _dbContext.Researchers
                .ToListAsync();
        }
    }
}
