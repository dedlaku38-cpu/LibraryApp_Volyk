using System;
using System.Collections.Generic;

namespace LibraryApp.Models;

public partial class FineType
{
    public int TypeId { get; set; }

    public string Name { get; set; } = null!;

    public decimal FixedAmount { get; set; }

    public virtual ICollection<Fine> Fines { get; set; } = new List<Fine>();
}
