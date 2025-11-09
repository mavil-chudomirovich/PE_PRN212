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
    public class ResearchProjectRepository : IResearchProjectRepository
    {
        private readonly ISp25researchDbContext _dbContext;

        public ResearchProjectRepository()
        {
            _dbContext = new Sp25researchDbContext();
        }

        public async Task<IEnumerable<ResearchProject>> GetAllAsync()
        {
            return await _dbContext.ResearchProjects
                .Include(r => r.LeadResearcher)
                .ToListAsync();
        }

        public async Task<IEnumerable<ResearchProject>> SearchAsync(string key)
        {
            return await _dbContext.ResearchProjects
                .Include(r => r.LeadResearcher)
                .Where(r => r.ResearchField.ToLower().Contains(key.ToLower()) || r.ProjectTitle.ToLower().Contains(key.ToLower()))
                .ToListAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var itemInDb = await _dbContext.ResearchProjects.FindAsync(id);
            if (itemInDb != null)
            {
                _dbContext.ResearchProjects.Remove(itemInDb);
                await _dbContext.SaveChangeAsync();
            }
        }

        public async Task UpdateAsync(ResearchProject researchProject)
        {
            var itemInDb = await _dbContext.ResearchProjects.FindAsync(researchProject.ProjectId)
                ?? throw new DirectoryNotFoundException("Research Project Not Found");

            itemInDb.ProjectTitle = researchProject.ProjectTitle;
            itemInDb.ResearchField = researchProject.ResearchField;
            itemInDb.StartDate = researchProject.StartDate;
            itemInDb.EndDate = researchProject.EndDate;
            itemInDb.LeadResearcherId = researchProject.LeadResearcherId;
            itemInDb.Budget = researchProject.Budget;
            await _dbContext.SaveChangeAsync();
        }

        public async Task AddAsync(ResearchProject researchProject)
        {
            await _dbContext.ResearchProjects.AddAsync(researchProject);
            await _dbContext.SaveChangeAsync();
        }

    }
}
