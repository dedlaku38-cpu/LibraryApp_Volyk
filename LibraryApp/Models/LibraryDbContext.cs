using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp.Models;

public partial class LibraryDbContext : DbContext
{
    public LibraryDbContext()
    {
    }

    public LibraryDbContext(DbContextOptions<LibraryDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Author> Authors { get; set; }

    public virtual DbSet<Book> Books { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Condition> Conditions { get; set; }

    public virtual DbSet<Copy> Copies { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<Faculty> Faculties { get; set; }

    public virtual DbSet<Fine> Fines { get; set; }

    public virtual DbSet<FineType> FineTypes { get; set; }

    public virtual DbSet<LoanLog> LoanLogs { get; set; }

    public virtual DbSet<Position> Positions { get; set; }

    public virtual DbSet<Publisher> Publishers { get; set; }

    public virtual DbSet<Reader> Readers { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    public virtual DbSet<Teacher> Teachers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Database=postgres;Username=postgres;Password=65748392");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Author>(entity =>
        {
            entity.HasKey(e => e.AuthorId).HasName("authors_pkey");

            entity.ToTable("authors");

            entity.Property(e => e.AuthorId).HasColumnName("author_id");
            entity.Property(e => e.Country)
                .HasMaxLength(100)
                .HasColumnName("country");
            entity.Property(e => e.FullName)
                .HasMaxLength(150)
                .HasColumnName("full_name");
        });

        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(e => e.Isbn).HasName("books_pkey");

            entity.ToTable("books");

            entity.Property(e => e.Isbn)
                .HasMaxLength(20)
                .HasColumnName("isbn");
            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.PublishYear).HasColumnName("publish_year");
            entity.Property(e => e.PublisherId).HasColumnName("publisher_id");
            entity.Property(e => e.Title)
                .HasMaxLength(255)
                .HasColumnName("title");

            entity.HasOne(d => d.Category).WithMany(p => p.Books)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("books_category_id_fkey");

            entity.HasOne(d => d.Publisher).WithMany(p => p.Books)
                .HasForeignKey(d => d.PublisherId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("books_publisher_id_fkey");

            entity.HasMany(d => d.Authors).WithMany(p => p.Isbns)
                .UsingEntity<Dictionary<string, object>>(
                    "BookAuthor",
                    r => r.HasOne<Author>().WithMany()
                        .HasForeignKey("AuthorId")
                        .HasConstraintName("book_authors_author_id_fkey"),
                    l => l.HasOne<Book>().WithMany()
                        .HasForeignKey("Isbn")
                        .HasConstraintName("book_authors_isbn_fkey"),
                    j =>
                    {
                        j.HasKey("Isbn", "AuthorId").HasName("book_authors_pkey");
                        j.ToTable("book_authors");
                        j.IndexerProperty<string>("Isbn")
                            .HasMaxLength(20)
                            .HasColumnName("isbn");
                        j.IndexerProperty<int>("AuthorId").HasColumnName("author_id");
                    });
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("categories_pkey");

            entity.ToTable("categories");

            entity.HasIndex(e => e.Name, "categories_name_key").IsUnique();

            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Condition>(entity =>
        {
            entity.HasKey(e => e.IdCond).HasName("conditions_pkey");

            entity.ToTable("conditions");

            entity.HasIndex(e => e.Name, "conditions_name_key").IsUnique();

            entity.Property(e => e.IdCond).HasColumnName("id_cond");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Copy>(entity =>
        {
            entity.HasKey(e => e.InvNumber).HasName("copies_pkey");

            entity.ToTable("copies");

            entity.Property(e => e.InvNumber)
                .HasMaxLength(50)
                .HasColumnName("inv_number");
            entity.Property(e => e.CurrentCondId).HasColumnName("current_cond_id");
            entity.Property(e => e.EntryDate)
                .HasDefaultValueSql("CURRENT_DATE")
                .HasColumnName("entry_date");
            entity.Property(e => e.Isbn)
                .HasMaxLength(20)
                .HasColumnName("isbn");
            entity.Property(e => e.Price)
                .HasPrecision(10, 2)
                .HasColumnName("price");

            entity.HasOne(d => d.CurrentCond).WithMany(p => p.Copies)
                .HasForeignKey(d => d.CurrentCondId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("copies_current_cond_id_fkey");

            entity.HasOne(d => d.IsbnNavigation).WithMany(p => p.Copies)
                .HasForeignKey(d => d.Isbn)
                .HasConstraintName("copies_isbn_fkey");
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.IdDep).HasName("departments_pkey");

            entity.ToTable("departments");

            entity.Property(e => e.IdDep).HasColumnName("id_dep");
            entity.Property(e => e.IdFac).HasColumnName("id_fac");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasColumnName("name");

            entity.HasOne(d => d.IdFacNavigation).WithMany(p => p.Departments)
                .HasForeignKey(d => d.IdFac)
                .HasConstraintName("departments_id_fac_fkey");
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.EmpId).HasName("employees_pkey");

            entity.ToTable("employees");

            entity.Property(e => e.EmpId).HasColumnName("emp_id");
            entity.Property(e => e.FullName)
                .HasMaxLength(150)
                .HasColumnName("full_name");
            entity.Property(e => e.Role)
                .HasMaxLength(100)
                .HasColumnName("role");
        });

        modelBuilder.Entity<Faculty>(entity =>
        {
            entity.HasKey(e => e.IdFac).HasName("faculties_pkey");

            entity.ToTable("faculties");

            entity.HasIndex(e => e.Name, "faculties_name_key").IsUnique();

            entity.Property(e => e.IdFac).HasColumnName("id_fac");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Fine>(entity =>
        {
            entity.HasKey(e => e.FineId).HasName("fines_pkey");

            entity.ToTable("fines");

            entity.Property(e => e.FineId).HasColumnName("fine_id");
            entity.Property(e => e.FineDate)
                .HasDefaultValueSql("CURRENT_DATE")
                .HasColumnName("fine_date");
            entity.Property(e => e.IdLog).HasColumnName("id_log");
            entity.Property(e => e.TypeId).HasColumnName("type_id");

            entity.HasOne(d => d.IdLogNavigation).WithMany(p => p.Fines)
                .HasForeignKey(d => d.IdLog)
                .HasConstraintName("fines_id_log_fkey");

            entity.HasOne(d => d.Type).WithMany(p => p.Fines)
                .HasForeignKey(d => d.TypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fines_type_id_fkey");
        });

        modelBuilder.Entity<FineType>(entity =>
        {
            entity.HasKey(e => e.TypeId).HasName("fine_types_pkey");

            entity.ToTable("fine_types");

            entity.Property(e => e.TypeId).HasColumnName("type_id");
            entity.Property(e => e.FixedAmount)
                .HasPrecision(10, 2)
                .HasColumnName("fixed_amount");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasColumnName("name");
        });

        modelBuilder.Entity<LoanLog>(entity =>
        {
            entity.HasKey(e => e.IdLog).HasName("loan_logs_pkey");

            entity.ToTable("loan_logs");

            entity.Property(e => e.IdLog).HasColumnName("id_log");
            entity.Property(e => e.EmpId).HasColumnName("emp_id");
            entity.Property(e => e.InvNumber)
                .HasMaxLength(50)
                .HasColumnName("inv_number");
            entity.Property(e => e.IssueCondId).HasColumnName("issue_cond_id");
            entity.Property(e => e.IssueDate)
                .HasDefaultValueSql("CURRENT_DATE")
                .HasColumnName("issue_date");
            entity.Property(e => e.ReturnCondId).HasColumnName("return_cond_id");
            entity.Property(e => e.ReturnDate).HasColumnName("return_date");
            entity.Property(e => e.TicketNum).HasColumnName("ticket_num");

            entity.HasOne(d => d.Emp).WithMany(p => p.LoanLogs)
                .HasForeignKey(d => d.EmpId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("loan_logs_emp_id_fkey");

            entity.HasOne(d => d.InvNumberNavigation).WithMany(p => p.LoanLogs)
                .HasForeignKey(d => d.InvNumber)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("loan_logs_inv_number_fkey");

            entity.HasOne(d => d.IssueCond).WithMany(p => p.LoanLogIssueConds)
                .HasForeignKey(d => d.IssueCondId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("loan_logs_issue_cond_id_fkey");

            entity.HasOne(d => d.ReturnCond).WithMany(p => p.LoanLogReturnConds)
                .HasForeignKey(d => d.ReturnCondId)
                .HasConstraintName("loan_logs_return_cond_id_fkey");

            entity.HasOne(d => d.TicketNumNavigation).WithMany(p => p.LoanLogs)
                .HasForeignKey(d => d.TicketNum)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("loan_logs_ticket_num_fkey");
        });

        modelBuilder.Entity<Position>(entity =>
        {
            entity.HasKey(e => e.IdPos).HasName("positions_pkey");

            entity.ToTable("positions");

            entity.HasIndex(e => e.Name, "positions_name_key").IsUnique();

            entity.Property(e => e.IdPos).HasColumnName("id_pos");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Publisher>(entity =>
        {
            entity.HasKey(e => e.PublisherId).HasName("publishers_pkey");

            entity.ToTable("publishers");

            entity.Property(e => e.PublisherId).HasColumnName("publisher_id");
            entity.Property(e => e.City)
                .HasMaxLength(100)
                .HasColumnName("city");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Reader>(entity =>
        {
            entity.HasKey(e => e.TicketNum).HasName("readers_pkey");

            entity.ToTable("readers");

            entity.Property(e => e.TicketNum).HasColumnName("ticket_num");
            entity.Property(e => e.FirstName)
                .HasMaxLength(100)
                .HasColumnName("first_name");
            entity.Property(e => e.LastName)
                .HasMaxLength(100)
                .HasColumnName("last_name");
            entity.Property(e => e.MiddleName)
                .HasMaxLength(100)
                .HasColumnName("middle_name");
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .HasColumnName("phone");
            entity.Property(e => e.RegDate)
                .HasDefaultValueSql("CURRENT_DATE")
                .HasColumnName("reg_date");
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.TicketNum).HasName("students_pkey");

            entity.ToTable("students");

            entity.Property(e => e.TicketNum)
                .ValueGeneratedNever()
                .HasColumnName("ticket_num");
            entity.Property(e => e.CourseYear).HasColumnName("course_year");
            entity.Property(e => e.GroupName)
                .HasMaxLength(50)
                .HasColumnName("group_name");

            entity.HasOne(d => d.TicketNumNavigation).WithOne(p => p.Student)
                .HasForeignKey<Student>(d => d.TicketNum)
                .HasConstraintName("students_ticket_num_fkey");
        });

        modelBuilder.Entity<Teacher>(entity =>
        {
            entity.HasKey(e => e.TicketNum).HasName("teachers_pkey");

            entity.ToTable("teachers");

            entity.Property(e => e.TicketNum)
                .ValueGeneratedNever()
                .HasColumnName("ticket_num");
            entity.Property(e => e.IdDep).HasColumnName("id_dep");
            entity.Property(e => e.IdPos).HasColumnName("id_pos");

            entity.HasOne(d => d.IdDepNavigation).WithMany(p => p.Teachers)
                .HasForeignKey(d => d.IdDep)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("teachers_id_dep_fkey");

            entity.HasOne(d => d.IdPosNavigation).WithMany(p => p.Teachers)
                .HasForeignKey(d => d.IdPos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("teachers_id_pos_fkey");

            entity.HasOne(d => d.TicketNumNavigation).WithOne(p => p.Teacher)
                .HasForeignKey<Teacher>(d => d.TicketNum)
                .HasConstraintName("teachers_ticket_num_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
