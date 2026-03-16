using System;
using System.Collections.Generic;

namespace LibraryApp.Models;

public partial class Department
{
    public int IdDep { get; set; }

    public string Name { get; set; } = null!;

    public int IdFac { get; set; }

    public virtual Faculty IdFacNavigation { get; set; } = null!;

    public virtual ICollection<Teacher> Teachers { get; set; } = new List<Teacher>();
}
