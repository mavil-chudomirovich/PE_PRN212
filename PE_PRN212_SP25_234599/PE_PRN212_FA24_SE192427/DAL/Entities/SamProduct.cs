using System;
using System.Collections.Generic;

#nullable disable

namespace DAL.Entities
{
    public partial class SamProduct
    {
        public SamProduct()
        {
            SamPreOrders = new HashSet<SamPreOrder>();
        }

        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int Ram { get; set; }
        public int Storage { get; set; }
        public int Price { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public virtual ICollection<SamPreOrder> SamPreOrders { get; set; }
    }
}
