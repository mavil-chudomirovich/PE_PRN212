using DAL.Entities;
using DAL.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Service
{
    public class CandidateService
    {
        private readonly CandidateRepository  _repo;

        public CandidateService()
        {
            _repo = new CandidateRepository();
        }

        public async Task<IEnumerable<Candidate>> GetAllAsync()
        {
            return await _repo.GetAllAsync() ?? [];
        }
    }
}
