using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace WebApplication7.DB;

public partial class PumatiContext : DbContext
{
    public PumatiContext()
    {
    }

    public PumatiContext(DbContextOptions<PumatiContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Application> Applications { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<GroupApplicationContact> GroupApplicationContacts { get; set; }

    public virtual DbSet<PersonalVisitor> PersonalVisitors { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("userid=student;password=student;database=Pumati;server=192.168.200.13", Microsoft.EntityFrameworkCore.ServerVersion.Parse("10.3.39-mariadb"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_general_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Application>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("Application");

            entity.HasIndex(e => e.DepartmentId, "FK_Application_Department_Id");

            entity.HasIndex(e => e.EmployeeId, "FK_Application_Employee_Id");

            entity.Property(e => e.Id).HasColumnType("int(11)");
            entity.Property(e => e.ApplicantEmail)
                .HasMaxLength(255)
                .HasColumnName("Applicant_email");
            entity.Property(e => e.ApplicationType)
                .HasColumnType("enum('Personal','Group')")
                .HasColumnName("Application_type");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime")
                .HasColumnName("Created_at");
            entity.Property(e => e.DepartmentId)
                .HasColumnType("int(11)")
                .HasColumnName("Department_id");
            entity.Property(e => e.EmployeeId)
                .HasColumnType("int(11)")
                .HasColumnName("Employee_id");
            entity.Property(e => e.EndDate).HasColumnName("End_date");
            entity.Property(e => e.Purpose).HasMaxLength(255);
            entity.Property(e => e.RejectionReason)
                .HasMaxLength(255)
                .HasColumnName("Rejection_reason");
            entity.Property(e => e.StartDate).HasColumnName("Start_date");
            entity.Property(e => e.Status).HasColumnType("enum('Pending','Approved','Rejected')");
            entity.Property(e => e.UpdatedAt)
                .HasMaxLength(255)
                .HasColumnName("Updated_at");

            entity.HasOne(d => d.Department).WithMany(p => p.Applications)
                .HasForeignKey(d => d.DepartmentId)
                .HasConstraintName("FK_Application_Department_Id");

            entity.HasOne(d => d.Employee).WithMany(p => p.Applications)
                .HasForeignKey(d => d.EmployeeId)
                .HasConstraintName("FK_Application_Employee_Id");
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("Department");

            entity.Property(e => e.Id).HasColumnType("int(11)");
            entity.Property(e => e.Code).HasMaxLength(255);
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("Employee");

            entity.Property(e => e.Id).HasColumnType("int(11)");
            entity.Property(e => e.DepartmentId)
                .HasColumnType("int(11)")
                .HasColumnName("Department_id");
            entity.Property(e => e.FullName)
                .HasMaxLength(255)
                .HasColumnName("Full_name");
        });

        modelBuilder.Entity<GroupApplicationContact>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("GroupApplicationContact");

            entity.HasIndex(e => e.ApplicationId, "FK_GroupApplicationContact_Application_Id");

            entity.Property(e => e.Id).HasColumnType("int(11)");
            entity.Property(e => e.ApplicationId)
                .HasColumnType("int(11)")
                .HasColumnName("Application_id");
            entity.Property(e => e.ContactEmail)
                .HasMaxLength(255)
                .HasColumnName("Contact_email");
            entity.Property(e => e.ContactName)
                .HasMaxLength(255)
                .HasColumnName("Contact_name");
            entity.Property(e => e.ContactPhone)
                .HasMaxLength(255)
                .HasColumnName("Contact_phone");
            entity.Property(e => e.Organization).HasMaxLength(255);

            entity.HasOne(d => d.Application).WithMany(p => p.GroupApplicationContacts)
                .HasForeignKey(d => d.ApplicationId)
                .HasConstraintName("FK_GroupApplicationContact_Application_Id");
        });

        modelBuilder.Entity<PersonalVisitor>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("PersonalVisitor");

            entity.HasIndex(e => e.ApplicationId, "FK_PersonalVisitor_Application_Id");

            entity.Property(e => e.Id).HasColumnType("int(11)");
            entity.Property(e => e.ApplicationId)
                .HasColumnType("int(11)")
                .HasColumnName("Application_id");
            entity.Property(e => e.BirthDate).HasColumnName("Birth_date");
            entity.Property(e => e.Email).HasMaxLength(50);
            entity.Property(e => e.FirstName)
                .HasMaxLength(255)
                .HasColumnName("First_name");
            entity.Property(e => e.LastName)
                .HasMaxLength(255)
                .HasColumnName("Last_name");
            entity.Property(e => e.Organization).HasMaxLength(255);
            entity.Property(e => e.PassportNumber)
                .HasMaxLength(6)
                .HasColumnName("Passport_number");
            entity.Property(e => e.PassportSeries)
                .HasMaxLength(4)
                .HasColumnName("Passport_series");
            entity.Property(e => e.Phone).HasMaxLength(255);

            entity.HasOne(d => d.Application).WithMany(p => p.PersonalVisitors)
                .HasForeignKey(d => d.ApplicationId)
                .HasConstraintName("FK_PersonalVisitor_Application_Id");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
