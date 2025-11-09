using BLL.Abstraction;
using DAL.Abstraction;
using DAL.Entities;
using DAL.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Service
{
    public class SamProductService : ISamProductService
    {
        private readonly ISamProductRepository _repo;

        public SamProductService()
        {
            _repo = new SamProductRepository();
        }

        public async Task<IEnumerable<SamProduct>> GetAllAsync()
        {
            return await _repo.GetAllAsync() ?? [];
        }
    }
}
