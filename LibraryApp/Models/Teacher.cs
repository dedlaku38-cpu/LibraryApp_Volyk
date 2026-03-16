using System;
using System.Collections.Generic;

namespace LibraryApp.Models;

public partial class Teacher
{
    public int TicketNum { get; set; }

    public int IdDep { get; set; }

    public int IdPos { get; set; }

    public virtual Department IdDepNavigation { get; set; } = null!;

    public virtual Position IdPosNavigation { get; set; } = null!;

    public virtual Reader TicketNumNavigation { get; set; } = null!;
}
