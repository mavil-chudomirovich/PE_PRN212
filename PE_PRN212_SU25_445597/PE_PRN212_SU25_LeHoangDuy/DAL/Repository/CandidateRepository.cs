using DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repository
{
    public class CandidateRepository
    {
        private readonly Su25jlptmockTestDbContext _dbContext;

        public CandidateRepository()
        {
            _dbContext = new Su25jlptmockTestDbContext();
        }

        public async Task<IEnumerable<Candidate>> GetAllAsync()
        {
            return await _dbContext.Candidates
                .ToListAsync();
        }
    }
}
