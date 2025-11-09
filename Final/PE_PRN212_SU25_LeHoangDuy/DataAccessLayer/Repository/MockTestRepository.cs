using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repository
{
    public class MockTestRepository
    {

        private readonly Su25jlptmockTestDbContext _dbContext;

        public MockTestRepository()
        {
            _dbContext = new Su25jlptmockTestDbContext();
        }

        public async Task<IEnumerable<MockTest>> GetAllAsync()
        {
            return await _dbContext.MockTests
                .Include(i => i.Candidate)
                .ToListAsync();
        }

        public async Task<IEnumerable<MockTest>> SearchAsync(string key)
        {
            return await _dbContext.MockTests
                .Include(i => i.Candidate)
                .Where(i => i.TestTitle.ToLower().Contains(key.ToLower()) || i.SkillArea.ToLower().Contains(key.ToLower())
                ).ToListAsync();

        }

        public async Task DeleteAsync(int id)
        {
            var itemInDb = await _dbContext.MockTests.FindAsync(id);
            if (itemInDb != null)
            {
                _dbContext.MockTests.Remove(itemInDb);
                await _dbContext.SaveChangesAsync();
            }
        }

        public async Task UpdateAsync(MockTest MockTest)
        {
            var itemInDb = await _dbContext.MockTests.FindAsync(MockTest.TestId)
                ?? throw new DirectoryNotFoundException("MockTest Not Found");

            itemInDb.TestTitle = MockTest.TestTitle;
            itemInDb.SkillArea = MockTest.SkillArea;
            itemInDb.StartTime = MockTest.StartTime;
            itemInDb.EndTime = MockTest.EndTime;
            itemInDb.CandidateId = MockTest.CandidateId;
            itemInDb.Score = MockTest.Score;

            await _dbContext.SaveChangesAsync();
        }

        public async Task AddAsync(MockTest MockTest)
        {
            await _dbContext.MockTests.AddAsync(MockTest);
            await _dbContext.SaveChangesAsync();
        }

    }
}
