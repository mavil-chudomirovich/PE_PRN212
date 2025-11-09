using DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.AppDbContext
{
    public interface ISp25researchDbContext
    {
         DbSet<ResearchProject> ResearchProjects { get; set; }

        DbSet<Researcher> Researchers { get; set; }

        DbSet<UserAccount> UserAccounts { get; set; }

        Task<int> SaveChangeAsync();
    }
}
