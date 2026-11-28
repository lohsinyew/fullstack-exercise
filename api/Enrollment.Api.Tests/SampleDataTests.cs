using Enrollment.Api.Data;
using Enrollment.Api.Models;

namespace Enrollment.Api.Tests;

/// <summary>Checks the sample data against the database rules.</summary>
public class SampleDataTests
{
    private static readonly DateTime Now = new(2026, 11, 28, 12, 0, 0, DateTimeKind.Utc);

    private readonly IReadOnlyList<StudentEnrollment> enrollments = EnrollmentSeeder.CreateSampleEnrollments(Now);

    [Fact]
    public void CreatesTheSampleEnrollmentCount()
    {
        Assert.Equal(EnrollmentSeeder.SampleEnrollmentCount, enrollments.Count);
    }

    [Fact]
    public void NoStudentIsEnrolledInTheSameCourseTwice()
    {
        var pairs = enrollments.Select(e => (e.Student.Email, e.CourseId)).ToList();

        Assert.Equal(pairs.Count, pairs.Distinct().Count());
    }

    [Fact]
    public void EveryCourseCountsTowardTheStudentsMajor()
    {
        foreach (var enrollment in enrollments)
        {
            Assert.Contains(enrollment.CourseId, ReferenceData.CourseIdsByMajorId[enrollment.Student.MajorId]);
        }
    }

    [Fact]
    public void EachEmailBelongsToOneStudent()
    {
        var students = enrollments.Select(e => e.Student).Distinct().ToList();

        Assert.Equal(students.Count, students.Select(student => student.Email).Distinct().Count());
    }

    [Fact]
    public void DatesAreInThePastAndInOrder()
    {
        Assert.All(enrollments, enrollment =>
        {
            Assert.True(enrollment.CreatedDate <= Now);
            Assert.True(enrollment.ModifiedDate >= enrollment.CreatedDate);
            Assert.True(enrollment.ModifiedDate <= Now);
            Assert.True(enrollment.CreatedDate >= enrollment.Student.CreatedDate);
        });
    }
}
