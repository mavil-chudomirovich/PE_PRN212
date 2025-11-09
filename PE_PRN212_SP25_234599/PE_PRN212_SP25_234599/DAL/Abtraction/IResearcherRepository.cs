using DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Abtraction
{
    public interface IResearcherRepository
    {
        Task<IEnumerable<Researcher>> GetAllAsync();
    }
}
