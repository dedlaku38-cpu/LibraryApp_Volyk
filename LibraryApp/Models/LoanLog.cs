using System;
using System.Collections.Generic;

namespace LibraryApp.Models;

public partial class LoanLog
{
    public int IdLog { get; set; }

    public int TicketNum { get; set; }

    public string InvNumber { get; set; } = null!;

    public int EmpId { get; set; }

    public DateOnly IssueDate { get; set; }

    public DateOnly? ReturnDate { get; set; }

    public int IssueCondId { get; set; }

    public int? ReturnCondId { get; set; }

    public virtual Employee Emp { get; set; } = null!;

    public virtual ICollection<Fine> Fines { get; set; } = new List<Fine>();

    public virtual Copy InvNumberNavigation { get; set; } = null!;

    public virtual Condition IssueCond { get; set; } = null!;

    public virtual Condition? ReturnCond { get; set; }

    public virtual Reader TicketNumNavigation { get; set; } = null!;
}
