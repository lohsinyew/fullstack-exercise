namespace Enrollment.Api.Models;

/// <summary>One student's enrollment in one course.</summary>
public class StudentEnrollment
{
    public int Id { get; set; }

    public int StudentId { get; set; }

    public Student Student { get; set; } = null!;

    public int CourseId { get; set; }

    public Course Course { get; set; } = null!;

    public EnrollmentStatus StatusId { get; set; }

    public DateTime CreatedDate { get; set; }

    public DateTime ModifiedDate { get; set; }
}
