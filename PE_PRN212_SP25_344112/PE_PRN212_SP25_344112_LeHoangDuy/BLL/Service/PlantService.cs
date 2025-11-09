using DAL.Entities;
using DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Service
{
    public class PlantService
    {
        private readonly PlantRepository _repo;
        public PlantService()
        {
            _repo = new PlantRepository();
        }
        public async Task<IEnumerable<Plant>> GetAllAsync()
        {
            return await _repo.GetAllAsync() ?? [];   
        }
    }
}
