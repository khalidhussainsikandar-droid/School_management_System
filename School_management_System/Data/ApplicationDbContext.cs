using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using School_management_System.Models;

namespace School_management_System.Data;

/// <summary>
/// Main DbContext for the School Management System.
/// Extends IdentityDbContext with ApplicationUser for authentication.
/// </summary>
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Student> Students => Set<Student>();
    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<Parent> Parents => Set<Parent>();
    public DbSet<Class> Classes => Set<Class>();
    public DbSet<StudentClass> StudentClasses => Set<StudentClass>();
    public DbSet<TeacherClass> TeacherClasses => Set<TeacherClass>();
    public DbSet<Attendance> Attendances => Set<Attendance>();
    public DbSet<Exam> Exams => Set<Exam>();
    public DbSet<Grade> Grades => Set<Grade>();
    public DbSet<Fee> Fees => Set<Fee>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<ParentStudent> ParentStudents => Set<ParentStudent>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<Timetable> Timetables => Set<Timetable>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // ============ Fluent API Configuration ============

        // --- Student ---
        builder.Entity<Student>(entity =>
        {
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.Email);
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(50);
        });

        // --- Class ---
        builder.Entity<Class>(entity =>
        {
            entity.HasIndex(e => new { e.Name, e.Section, e.AcademicYear }).IsUnique();
        });

        // --- StudentClass (Unique: One student in one class per enrollment) ---
        builder.Entity<StudentClass>(entity =>
        {
            entity.HasIndex(e => new { e.StudentId, e.ClassId }).IsUnique();
            entity.HasOne(sc => sc.Student)
                .WithMany(s => s.StudentClasses)
                .HasForeignKey(sc => sc.StudentId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(sc => sc.Class)
                .WithMany(c => c.StudentClasses)
                .HasForeignKey(sc => sc.ClassId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // --- TeacherClass ---
        builder.Entity<TeacherClass>(entity =>
        {
            entity.HasOne(tc => tc.Teacher)
                .WithMany(t => t.TeacherClasses)
                .HasForeignKey(tc => tc.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(tc => tc.Class)
                .WithMany(c => c.TeacherClasses)
                .HasForeignKey(tc => tc.ClassId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // --- Attendance (Unique: One record per student per class per date) ---
        builder.Entity<Attendance>(entity =>
        {
            entity.HasIndex(e => new { e.StudentId, e.ClassId, e.AttendanceDate }).IsUnique();
            entity.HasIndex(e => new { e.ClassId, e.AttendanceDate });
            entity.HasOne(a => a.Student)
                .WithMany(s => s.Attendances)
                .HasForeignKey(a => a.StudentId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(a => a.Class)
                .WithMany(c => c.Attendances)
                .HasForeignKey(a => a.ClassId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(a => a.MarkedByTeacher)
                .WithMany(t => t.AttendancesMarked)
                .HasForeignKey(a => a.MarkedByTeacherId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // --- Exam ---
        builder.Entity<Exam>(entity =>
        {
            entity.HasOne(e => e.Class)
                .WithMany(c => c.Exams)
                .HasForeignKey(e => e.ClassId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // --- Grade (Unique: One grade per student per exam) ---
        builder.Entity<Grade>(entity =>
        {
            entity.HasIndex(e => new { e.StudentId, e.ExamId }).IsUnique();
            entity.Property(e => e.MarksObtained).HasPrecision(18, 2);
            entity.Property(e => e.GPA).HasPrecision(3, 2);
            entity.Property(e => e.Percentage).HasPrecision(5, 2);
            entity.HasOne(g => g.Student)
                .WithMany(s => s.Grades)
                .HasForeignKey(g => g.StudentId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(g => g.Exam)
                .WithMany(e => e.Grades)
                .HasForeignKey(g => g.ExamId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // --- Fee ---
        builder.Entity<Fee>(entity =>
        {
            entity.HasIndex(e => new { e.StudentId, e.Status });
            entity.HasIndex(e => e.DueDate);
            entity.Property(e => e.Amount).HasPrecision(18, 2);
            entity.Property(e => e.LateFeeAmount).HasPrecision(18, 2);
            entity.HasOne(f => f.Student)
                .WithMany(s => s.Fees)
                .HasForeignKey(f => f.StudentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // --- Payment (Cascade when Fee is deleted - optional, we typically don't delete fees) ---
        builder.Entity<Payment>(entity =>
        {
            entity.Property(e => e.Amount).HasPrecision(18, 2);
            entity.HasIndex(e => e.ReceiptNumber).IsUnique();
            entity.HasOne(p => p.Fee)
                .WithMany(f => f.Payments)
                .HasForeignKey(p => p.FeeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // --- ParentStudent ---
        builder.Entity<ParentStudent>(entity =>
        {
            entity.HasIndex(e => new { e.ParentId, e.StudentId }).IsUnique();
            entity.HasOne(ps => ps.Parent)
                .WithMany(p => p.ParentStudents)
                .HasForeignKey(ps => ps.ParentId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(ps => ps.Student)
                .WithMany(s => s.ParentStudents)
                .HasForeignKey(ps => ps.StudentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // --- Notification ---
        builder.Entity<Notification>(entity =>
        {
            entity.HasIndex(e => new { e.RecipientUserId, e.SentAt });
            entity.HasOne(n => n.Student)
                .WithMany(s => s.Notifications)
                .HasForeignKey(n => n.StudentId)
                .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(n => n.Parent)
                .WithMany(p => p.Notifications)
                .HasForeignKey(n => n.ParentId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // --- Timetable ---
        builder.Entity<Timetable>(entity =>
        {
            entity.HasOne(t => t.Class)
                .WithMany(c => c.Timetables)
                .HasForeignKey(t => t.ClassId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(t => t.Teacher)
                .WithMany(te => te.Timetables)
                .HasForeignKey(t => t.TeacherId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
}
