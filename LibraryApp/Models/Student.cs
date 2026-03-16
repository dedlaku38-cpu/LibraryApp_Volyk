using System;
using System.Collections.Generic;

namespace LibraryApp.Models;

public partial class Student
{
    public int TicketNum { get; set; }

    public string GroupName { get; set; } = null!;

    public int CourseYear { get; set; }

    public virtual Reader TicketNumNavigation { get; set; } = null!;
}
