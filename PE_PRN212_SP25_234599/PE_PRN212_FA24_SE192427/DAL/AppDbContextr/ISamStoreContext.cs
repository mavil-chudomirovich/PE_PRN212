using DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.AppDbContextr
{
    public interface ISamStoreContext
    {
        DbSet<Member> Members { get; set; }
        DbSet<SamPreOrder> SamPreOrders { get; set; }
        DbSet<SamProduct> SamProducts { get; set; }
        Task<int> SaveChangeAsync();

    }
}
