using System;
using System.Collections.Generic;

namespace LibraryApp.Models;

public partial class Employee
{
    public int EmpId { get; set; }

    public string FullName { get; set; } = null!;

    public string Role { get; set; } = null!;

    public virtual ICollection<LoanLog> LoanLogs { get; set; } = new List<LoanLog>();
}
