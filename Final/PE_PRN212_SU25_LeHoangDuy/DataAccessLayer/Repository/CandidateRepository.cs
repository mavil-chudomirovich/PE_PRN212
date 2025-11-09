using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repository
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
