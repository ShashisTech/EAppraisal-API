using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace EAppraisalAPI.Models;

public partial class EAppraisalDbContext : DbContext
{
    public EAppraisalDbContext()
    {
    }

    public EAppraisalDbContext(DbContextOptions<EAppraisalDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Appraisal> Appraisals { get; set; }

    public virtual DbSet<Ctcdetail> Ctcdetails { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<EmployeeComment> EmployeeComments { get; set; }

    public virtual DbSet<ManagerComment> ManagerComments { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=EAppraisalApp;Trusted_Connection=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Appraisal>(entity =>
        {
            entity.HasKey(e => e.AppraisalId).HasName("PK__Appraisa__711680F6B6D75521");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Hrid).HasColumnName("HRId");
            entity.Property(e => e.Status).HasMaxLength(20);

            entity.HasOne(d => d.Employee).WithMany(p => p.AppraisalEmployees)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Appraisal__Emplo__52593CB8");

            entity.HasOne(d => d.Hr).WithMany(p => p.AppraisalHrs)
                .HasForeignKey(d => d.Hrid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Appraisals__HRId__5441852A");

            entity.HasOne(d => d.Manager).WithMany(p => p.AppraisalManagers)
                .HasForeignKey(d => d.ManagerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Appraisal__Manag__534D60F1");
        });

        modelBuilder.Entity<Ctcdetail>(entity =>
        {
            entity.HasKey(e => e.CtcdetailId).HasName("PK__CTCDetai__71F44188CE5AB1A9");

            entity.ToTable("CTCDetails");

            entity.Property(e => e.CtcdetailId).HasColumnName("CTCDetailId");
            entity.Property(e => e.BasicSalary).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.DearnessAllowance).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.FoodAllowance).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.HouseRentAllowance).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ProvidentFund).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Appraisal).WithMany(p => p.Ctcdetails)
                .HasForeignKey(d => d.AppraisalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__CTCDetail__Appra__3C69FB99");
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.DepartmentId).HasName("PK__Departme__B2079BEDDDA74B2B");

            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.EmployeeId).HasName("PK__Employee__7AD04F116BE26034");

            entity.Property(e => e.Address).HasMaxLength(200);
            entity.Property(e => e.City).HasMaxLength(50);
            entity.Property(e => e.Gender).HasMaxLength(10);
            entity.Property(e => e.MaritalStatus).HasMaxLength(20);
            entity.Property(e => e.Mobile).HasMaxLength(20);
            entity.Property(e => e.Pan)
                .HasMaxLength(20)
                .HasColumnName("PAN");
            entity.Property(e => e.PassportNo).HasMaxLength(20);
            entity.Property(e => e.PersonalPhone).HasMaxLength(20);

            entity.HasOne(d => d.Department).WithMany(p => p.Employees)
                .HasForeignKey(d => d.DepartmentId)
                .HasConstraintName("FK__Employees__Depar__2C3393D0");

            entity.HasOne(d => d.ReportsToNavigation).WithMany(p => p.InverseReportsToNavigation)
                .HasForeignKey(d => d.ReportsTo)
                .HasConstraintName("FK__Employees__Repor__2B3F6F97");

            entity.HasOne(d => d.User).WithMany(p => p.Employees)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Employees__UserI__2A4B4B5E");
        });

        modelBuilder.Entity<EmployeeComment>(entity =>
        {
            entity.HasKey(e => e.EmployeeCommentId).HasName("PK__Employee__5197AE9C734B0625");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Appraisal).WithMany(p => p.EmployeeComments)
                .HasForeignKey(d => d.AppraisalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__EmployeeC__Appra__38996AB5");
        });

        modelBuilder.Entity<ManagerComment>(entity =>
        {
            entity.HasKey(e => e.ManagerCommentId).HasName("PK__ManagerC__60EC38C540FEA6D1");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Appraisal).WithMany(p => p.ManagerComments)
                .HasForeignKey(d => d.AppraisalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ManagerCo__Appra__34C8D9D1");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CC4CDE963003");

            entity.HasIndex(e => e.Username, "UQ__Users__536C85E45A79E664").IsUnique();

            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.PasswordHash).HasMaxLength(256);
            entity.Property(e => e.Role).HasMaxLength(20);
            entity.Property(e => e.Username).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
