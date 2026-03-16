using System;
using System.Collections.Generic;

namespace LibraryApp.Models;

public partial class Reader
{
    public int TicketNum { get; set; }

    public string LastName { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string? MiddleName { get; set; }

    public string? Phone { get; set; }

    public DateOnly? RegDate { get; set; }

    public virtual ICollection<LoanLog> LoanLogs { get; set; } = new List<LoanLog>();

    public virtual Student? Student { get; set; }

    public virtual Teacher? Teacher { get; set; }
}
