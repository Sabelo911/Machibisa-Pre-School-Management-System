using System.Linq.Expressions;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Preschool.Core.Common;
using Preschool.Core.Entities;
using Preschool.Infrastructure.Identity;

namespace Preschool.Infrastructure.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Student> Students => Set<Student>();
    
    public DbSet<Guardian> Guardians => Set<Guardian>();
    public DbSet<StudentGuardian> StudentGuardians => Set<StudentGuardian>();
    public DbSet<Staff> Staff => Set<Staff>();
    public DbSet<Classroom> Classrooms => Set<Classroom>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    public DbSet<AcademicYear> AcademicYears => Set<AcademicYear>();
    public DbSet<Grade> Grades => Set<Grade>();
    public DbSet<Attendance> Attendances => Set<Attendance>();
    public DbSet<Certificate> Certificates => Set<Certificate>();
    public DbSet<Supply> Supplies => Set<Supply>();
    public DbSet<SupplyTransaction> SupplyTransactions => Set<SupplyTransaction>();
    public DbSet<FinancialTransaction> FinancialTransactions => Set<FinancialTransaction>();
    public DbSet<YearPlan> YearPlans => Set<YearPlan>();
    public DbSet<Reminder> Reminders => Set<Reminder>();
    public DbSet<IdNumberChangeLog> IdNumberChangeLogs => Set<IdNumberChangeLog>();
    public DbSet<StudentDocument> StudentDocuments => Set<StudentDocument>();
    public DbSet<GuardianDocument> GuardianDocuments => Set<GuardianDocument>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Global soft-delete filter on every BaseEntity subclass
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
            {
                var parameter = Expression.Parameter(entityType.ClrType, "e");
                var body = Expression.Equal(
                    Expression.Property(parameter, nameof(BaseEntity.IsDeleted)),
                    Expression.Constant(false));
                modelBuilder.Entity(entityType.ClrType)
                    .HasQueryFilter(Expression.Lambda(body, parameter));
            }
        }

        // Relationships that need explicit configuration
        modelBuilder.Entity<Student>()
            .HasOne(s => s.Classroom)
            .WithMany(c => c.Students)
            .HasForeignKey(s => s.ClassroomId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Classroom>()
            .HasOne(c => c.Teacher)
            .WithMany(s => s.Classrooms)
            .HasForeignKey(c => c.TeacherId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<FinancialTransaction>()
            .HasOne(f => f.Student)
            .WithMany()
            .HasForeignKey(f => f.StudentId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<FinancialTransaction>()
            .HasOne(f => f.Staff)
            .WithMany()
            .HasForeignKey(f => f.StaffId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<YearPlan>()
            .HasOne(y => y.ResponsibleStaff)
            .WithMany(s => s.YearPlans)
            .HasForeignKey(y => y.ResponsibleStaffId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Reminder>()
            .HasOne(r => r.AssignedStaff)
            .WithMany()
            .HasForeignKey(r => r.AssignedStaffId)
            .OnDelete(DeleteBehavior.SetNull);

        // Unique indexes that express real business rules
        modelBuilder.Entity<Attendance>()
            .HasIndex(a => new { a.StudentId, a.Date })
            .IsUnique();

        modelBuilder.Entity<Enrollment>()
            .HasIndex(e => new { e.StudentId, e.AcademicYearId })
            .IsUnique();

        // Composite index for report-card lookups
        modelBuilder.Entity<Grade>()
            .HasIndex(g => new { g.StudentId, g.Subject, g.Term });

        // Decimal precision — money vs. score have different needs
        modelBuilder.Entity<Staff>()
            .Property(s => s.Salary).HasPrecision(18, 2);

        modelBuilder.Entity<Enrollment>()
            .Property(e => e.TuitionFee).HasPrecision(18, 2);

        modelBuilder.Entity<FinancialTransaction>()
            .Property(f => f.Amount).HasPrecision(18, 2);

        modelBuilder.Entity<Supply>()
            .Property(s => s.UnitCost).HasPrecision(18, 4);

        modelBuilder.Entity<SupplyTransaction>()
            .Property(s => s.UnitCost).HasPrecision(18, 4);

        modelBuilder.Entity<Grade>()
            .Property(g => g.Score).HasPrecision(5, 2);

                    // Student <-> Guardian (many-to-many via StudentGuardian)
        modelBuilder.Entity<StudentGuardian>()
            .HasIndex(sg => new { sg.StudentId, sg.GuardianId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        modelBuilder.Entity<StudentGuardian>()
            .HasOne(sg => sg.Student)
            .WithMany(s => s.GuardianLinks)
            .HasForeignKey(sg => sg.StudentId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<StudentGuardian>()
            .HasOne(sg => sg.Guardian)
            .WithMany(g => g.StudentLinks)
            .HasForeignKey(sg => sg.GuardianId)
            .OnDelete(DeleteBehavior.Cascade);

        // Guardian email unique when present (SQL Server filtered index)
        modelBuilder.Entity<Guardian>()
            .HasIndex(g => g.Email)
            .IsUnique()
            .HasFilter("[Email] IS NOT NULL AND [Email] <> ''");
        
                modelBuilder.Entity<Guardian>()
            .Property(g => g.IdNumber)
            .HasMaxLength(50);

        modelBuilder.Entity<Guardian>()
            .HasIndex(g => g.IdNumber)
            .IsUnique();

        modelBuilder.Entity<Student>()
            .Property(s => s.BirthCertificateNumber)
            .HasMaxLength(50);

        modelBuilder.Entity<Student>()
            .HasIndex(s => s.BirthCertificateNumber)
            .IsUnique();
        
                // Student documents — cascade with parent, composite index for checklist
        modelBuilder.Entity<StudentDocument>()
            .HasOne(d => d.Student)
            .WithMany()
            .HasForeignKey(d => d.StudentId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<StudentDocument>()
            .HasIndex(d => new { d.StudentId, d.DocumentType });

        // Guardian documents — cascade with parent, composite index for checklist
        modelBuilder.Entity<GuardianDocument>()
            .HasOne(d => d.Guardian)
            .WithMany()
            .HasForeignKey(d => d.GuardianId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<GuardianDocument>()
            .HasIndex(d => new { d.GuardianId, d.DocumentType });
    }
}