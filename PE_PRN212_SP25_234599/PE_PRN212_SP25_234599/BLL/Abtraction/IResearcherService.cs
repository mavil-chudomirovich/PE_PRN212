using DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Abtraction
{
    public interface IResearcherService
    {
        Task<IEnumerable<Researcher>> GetAllAsync();
        
    }
}
