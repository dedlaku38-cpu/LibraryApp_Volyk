using System;
using System.Collections.Generic;

namespace LibraryApp.Models;

public partial class Condition
{
    public int IdCond { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Copy> Copies { get; set; } = new List<Copy>();

    public virtual ICollection<LoanLog> LoanLogIssueConds { get; set; } = new List<LoanLog>();

    public virtual ICollection<LoanLog> LoanLogReturnConds { get; set; } = new List<LoanLog>();
}
