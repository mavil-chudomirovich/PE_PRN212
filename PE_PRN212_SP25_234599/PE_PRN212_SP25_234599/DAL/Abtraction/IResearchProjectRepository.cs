using DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Abtraction
{
    public interface IResearchProjectRepository
    {
        Task<IEnumerable<ResearchProject>> GetAllAsync();
        Task<IEnumerable<ResearchProject>> SearchAsync(string key);
        Task DeleteAsync(int id);
        Task AddAsync(ResearchProject researchProject);
        Task UpdateAsync(ResearchProject researchProject);


    }
}
