using System;
using System.Collections.Generic;

namespace cs_ivde6f_eresznye.Models;

public partial class Category
{
    public int CategorySk { get; set; }

    public string CategoryName { get; set; } = null!;

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
