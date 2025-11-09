using DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repository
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
                .Include(m => m.Candidate)
                .Where(m => m.TestTitle.ToLower().Contains(key.ToLower()) || m.SkillArea.ToLower().Contains(key.ToLower())).ToListAsync();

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

        public async Task UpdateAsync(MockTest mockTest)
        {
            var itemInDb = await _dbContext.MockTests.FindAsync(mockTest.TestId)
                ?? throw new DirectoryNotFoundException("MockTest Not Found");

            itemInDb.TestTitle = mockTest.TestTitle;
            itemInDb.SkillArea = mockTest.SkillArea;
            itemInDb.StartTime = mockTest.StartTime;
            itemInDb.Score = mockTest.Score;
            itemInDb.CandidateId = mockTest.CandidateId;
            itemInDb.EndTime = mockTest.EndTime;
            await _dbContext.SaveChangesAsync();
        }

        public async Task AddAsync(MockTest MockTest)
        {
            await _dbContext.MockTests.AddAsync(MockTest);
            await _dbContext.SaveChangesAsync();
        }

    }

}
