using System;
using System.Collections.Generic;

namespace LibraryApp.Models;

public partial class Author
{
    public int AuthorId { get; set; }

    public string FullName { get; set; } = null!;

    public string? Country { get; set; }

    public virtual ICollection<Book> Isbns { get; set; } = new List<Book>();
}
