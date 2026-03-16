using System;
using System.Collections.Generic;

namespace LibraryApp.Models;

public partial class Position
{
    public int IdPos { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Teacher> Teachers { get; set; } = new List<Teacher>();
}
