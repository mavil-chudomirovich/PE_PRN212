using DataAccessLayer.Entities;
using DataAccessLayer.Repository;

namespace BLL.Service
{
    public class CandidateService
    {
        private readonly CandidateRepository _repo;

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
