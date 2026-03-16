using System;
using System.Collections.Generic;

namespace LibraryApp.Models;

public partial class Faculty
{
    public int IdFac { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Department> Departments { get; set; } = new List<Department>();
}
