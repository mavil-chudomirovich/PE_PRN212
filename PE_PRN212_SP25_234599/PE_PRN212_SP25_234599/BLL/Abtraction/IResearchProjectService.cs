using DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Abtraction
{
    public interface IResearchProjectService
    {
        Task<IEnumerable<ResearchProject>> GetAllAsync();
        Task<IEnumerable<ResearchProject>> SearchAsync(string key);
        Task DeleteAsync(int id);
        Task AddAsync(string? leadResearcherId, string? projectTile, string? researchField,
           string? startDate, string? endDate, string? budget);
        Task UpdateAsync(string id, string? leadResearcherId, string? projectTile, string? researchField,
           string? startDate, string? endDate, string? budget);
    }
}
