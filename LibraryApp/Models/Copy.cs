using System;
using System.Collections.Generic;

namespace LibraryApp.Models;

public partial class Copy
{
    public string InvNumber { get; set; } = null!;

    public string Isbn { get; set; } = null!;

    public decimal? Price { get; set; }

    public DateOnly? EntryDate { get; set; }

    public int CurrentCondId { get; set; }

    public virtual Condition CurrentCond { get; set; } = null!;

    public virtual Book IsbnNavigation { get; set; } = null!;

    public virtual ICollection<LoanLog> LoanLogs { get; set; } = new List<LoanLog>();
}
