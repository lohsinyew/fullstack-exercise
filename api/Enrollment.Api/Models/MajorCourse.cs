namespace Enrollment.Api.Models;

/// <summary>Links a course to a major (many-to-many).</summary>
public class MajorCourse
{
    public int MajorId { get; set; }

    public Major Major { get; set; } = null!;

    public int CourseId { get; set; }

    public Course Course { get; set; } = null!;
}
