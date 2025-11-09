using System;
using System.Collections.Generic;

namespace DAL.Entities;

public partial class Brand
{
    public string BrandId { get; set; } = null!;

    public string? BrandName { get; set; }
}
