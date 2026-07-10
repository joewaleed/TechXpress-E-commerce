using System;
using System.Collections.Generic;

namespace Lamasat.Domain;

public partial class Category
{
    public int CategoryId { get; set; }

    public string NameEn { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;

    public string? SubCategory { get; set; }

    public int? ParentId { get; set; }

    public virtual ICollection<Category> InverseParent { get; set; } = new List<Category>();

    public virtual Category? Parent { get; set; }

    public ICollection<Product> Products { get; set; } = new List<Product>();
}
