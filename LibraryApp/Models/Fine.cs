using System;
using System.Collections.Generic;

namespace LibraryApp.Models;

public partial class Fine
{
    public int FineId { get; set; }

    public int IdLog { get; set; }

    public int TypeId { get; set; }

    public DateOnly FineDate { get; set; }

    public virtual LoanLog IdLogNavigation { get; set; } = null!;

    public virtual FineType Type { get; set; } = null!;
}
