using BLL.Abtraction;
using DAL.Abtraction;
using DAL.Entities;
using DAL.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Service
{
    public class ResearcherService : IResearcherService
    {
        private readonly IResearcherRepository _repo;
        public ResearcherService()
        {
            _repo = new ResearcherRepository();
        }
        public async Task<IEnumerable<Researcher>> GetAllAsync()
        {
            return await _repo.GetAllAsync() ?? [];
        }
    }
}
