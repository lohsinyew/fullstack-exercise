using Enrollment.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Enrollment.Api.Data;

public class EnrollmentDbContext(DbContextOptions<EnrollmentDbContext> options) : DbContext(options)
{
    public DbSet<Status> Statuses { get; set; } = null!;

    public DbSet<Major> Majors { get; set; } = null!;

    public DbSet<Course> Courses { get; set; } = null!;

    public DbSet<MajorCourse> MajorCourses { get; set; } = null!;

    public DbSet<Student> Students { get; set; } = null!;

    public DbSet<StudentEnrollment> Enrollments { get; set; } = null!;

    /// <summary>Marks DateTime values as UTC when they are read.</summary>
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ConfigureStatus(modelBuilder);
        ConfigureMajor(modelBuilder);
        ConfigureCourse(modelBuilder);
        ConfigureMajorCourse(modelBuilder);
        ConfigureStudent(modelBuilder);
        ConfigureEnrollment(modelBuilder);
    }

    private static void ConfigureStatus(ModelBuilder modelBuilder)
    {
        var status = modelBuilder.Entity<Status>();

        status.ToTable("Statuses");
        status.Property(s => s.Id).HasConversion<byte>().ValueGeneratedNever();
        status.Property(s => s.Name).HasMaxLength(20);
        status.HasIndex(s => s.Name).IsUnique();
        status.HasData(ReferenceData.Statuses);
    }

    private static void ConfigureMajor(ModelBuilder modelBuilder)
    {
        var major = modelBuilder.Entity<Major>();

        major.ToTable("Majors");
        major.Property(m => m.Code).HasMaxLength(10);
        major.Property(m => m.Name).HasMaxLength(100);
        major.HasIndex(m => m.Code).IsUnique();
        major.HasIndex(m => m.Name).IsUnique();
        major.HasData(ReferenceData.Majors);
    }

    private static void ConfigureCourse(ModelBuilder modelBuilder)
    {
        var course = modelBuilder.Entity<Course>();

        course.ToTable("Courses");
        course.Property(c => c.Code).HasMaxLength(20);
        course.Property(c => c.Title).HasMaxLength(200);
        course.HasIndex(c => c.Code).IsUnique();
        course.HasData(ReferenceData.Courses);
    }

    private static void ConfigureMajorCourse(ModelBuilder modelBuilder)
    {
        var majorCourse = modelBuilder.Entity<MajorCourse>();

        majorCourse.ToTable("MajorCourses");
        majorCourse.HasKey(mc => new { mc.MajorId, mc.CourseId });
        majorCourse.HasOne(mc => mc.Major)
            .WithMany()
            .HasForeignKey(mc => mc.MajorId)
            .OnDelete(DeleteBehavior.Restrict);
        majorCourse.HasOne(mc => mc.Course)
            .WithMany()
            .HasForeignKey(mc => mc.CourseId)
            .OnDelete(DeleteBehavior.Restrict);
        majorCourse.HasIndex(mc => mc.CourseId);
        majorCourse.HasData(ReferenceData.MajorCourses.Select(mc => new { mc.MajorId, mc.CourseId }));
    }

    private static void ConfigureStudent(ModelBuilder modelBuilder)
    {
        var student = modelBuilder.Entity<Student>();

        student.ToTable("Students");
        student.Property(s => s.FullName).HasMaxLength(200);
        student.Property(s => s.Email).HasMaxLength(200);
        student.HasIndex(s => s.Email).IsUnique();
        student.HasIndex(s => s.FullName);
        student.HasOne(s => s.Major)
            .WithMany()
            .HasForeignKey(s => s.MajorId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureEnrollment(ModelBuilder modelBuilder)
    {
        var enrollment = modelBuilder.Entity<StudentEnrollment>();

        enrollment.ToTable("Enrollments");
        enrollment.Property(e => e.StatusId).HasConversion<byte>();
        enrollment.HasOne(e => e.Student)
            .WithMany()
            .HasForeignKey(e => e.StudentId)
            .OnDelete(DeleteBehavior.Restrict);
        enrollment.HasOne(e => e.Course)
            .WithMany()
            .HasForeignKey(e => e.CourseId)
            .OnDelete(DeleteBehavior.Restrict);
        enrollment.HasOne<Status>()
            .WithMany()
            .HasForeignKey(e => e.StatusId)
            .OnDelete(DeleteBehavior.Restrict);

        // One enrollment per student and course.
        enrollment.HasIndex(e => new { e.StudentId, e.CourseId }).IsUnique();
        enrollment.HasIndex(e => e.CourseId);
        enrollment.HasIndex(e => e.CreatedDate);
    }
}
