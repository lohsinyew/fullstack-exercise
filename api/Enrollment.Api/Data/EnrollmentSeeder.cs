using Enrollment.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Enrollment.Api.Data;

/// <summary>Loads repeatable sample data for demos.</summary>
public static class EnrollmentSeeder
{
    public const int SampleEnrollmentCount = 300;

    private const int MaxCoursesPerStudent = 3;
    private const int RandomSeed = 2026;
    private const int MaxDaysAgo = 180;

    private static readonly string[] FirstNames =
    [
        "Olivia", "Liam", "Emma", "Noah", "Ava", "Ethan", "Sophia", "Mason", "Isabella", "Lucas",
        "Mia", "Logan", "Amelia", "James", "Harper", "Benjamin", "Evelyn", "Elijah", "Priya", "Wei",
        "Carlos", "Fatima", "Hiroshi", "Aisha", "Mateo", "Zara", "Omar", "Chloe", "Diego", "Nina"
    ];

    private static readonly string[] LastNames =
    [
        "Smith", "Johnson", "Williams", "Brown", "Jones", "Garcia", "Miller", "Davis", "Martinez", "Lee",
        "Patel", "Nguyen", "Kim", "Chen", "Singh", "Anderson", "Taylor", "Thomas", "Moore", "Clark",
        "Rossi", "Khan", "Silva", "Tanaka", "Ivanov", "Okafor", "Haddad", "Novak", "Lopez", "Walker"
    ];

    public static async Task SeedAsync(EnrollmentDbContext dbContext, CancellationToken cancellationToken = default)
    {
        if (await dbContext.Students.AnyAsync(cancellationToken))
        {
            return;
        }

        dbContext.Enrollments.AddRange(CreateSampleEnrollments(DateTime.UtcNow));
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    /// <summary>Creates the sample enrollments, each in a course of the student's major.</summary>
    public static IReadOnlyList<StudentEnrollment> CreateSampleEnrollments(DateTime now)
    {
        var random = new Random(RandomSeed);
        var enrollments = new List<StudentEnrollment>(SampleEnrollmentCount);
        var studentNumber = 0;

        while (enrollments.Count < SampleEnrollmentCount)
        {
            var student = CreateStudent(random, now, ++studentNumber);
            var courseIds = PickCourseIds(random, student.MajorId, SampleEnrollmentCount - enrollments.Count);

            foreach (var courseId in courseIds)
            {
                enrollments.Add(CreateEnrollment(random, now, student, courseId));
            }
        }

        return enrollments;
    }

    private static Student CreateStudent(Random random, DateTime now, int studentNumber)
    {
        var firstName = FirstNames[random.Next(FirstNames.Length)];
        var lastName = LastNames[random.Next(LastNames.Length)];
        var createdDate = now.AddDays(-random.Next(1, MaxDaysAgo)).AddMinutes(-random.Next(0, 1440));

        return new Student
        {
            FullName = $"{firstName} {lastName}",
            Email = $"{firstName}.{lastName}{studentNumber}@university.edu".ToLowerInvariant(),
            MajorId = ReferenceData.Majors[random.Next(ReferenceData.Majors.Count)].Id,
            CreatedDate = createdDate,
            ModifiedDate = createdDate
        };
    }

    private static List<int> PickCourseIds(Random random, int majorId, int maxCount)
    {
        var courseCount = Math.Min(random.Next(1, MaxCoursesPerStudent + 1), maxCount);
        var remainingCourseIds = new List<int>(ReferenceData.CourseIdsByMajorId[majorId]);
        var pickedCourseIds = new List<int>();

        while (pickedCourseIds.Count < courseCount)
        {
            var position = random.Next(remainingCourseIds.Count);
            pickedCourseIds.Add(remainingCourseIds[position]);
            remainingCourseIds.RemoveAt(position);
        }

        return pickedCourseIds;
    }

    private static StudentEnrollment CreateEnrollment(Random random, DateTime now, Student student, int courseId)
    {
        var createdDate = Min(student.CreatedDate.AddHours(random.Next(0, 72)), now);
        var wasChanged = random.Next(3) == 0;

        return new StudentEnrollment
        {
            Student = student,
            CourseId = courseId,
            StatusId = PickStatus(random),
            CreatedDate = createdDate,
            ModifiedDate = wasChanged ? Min(createdDate.AddDays(random.Next(1, 10)), now) : createdDate
        };
    }

    private static EnrollmentStatus PickStatus(Random random)
    {
        var percent = random.Next(100);

        if (percent < 65) return EnrollmentStatus.Enrolled;
        if (percent < 85) return EnrollmentStatus.Waitlisted;
        return EnrollmentStatus.Dropped;
    }

    private static DateTime Min(DateTime first, DateTime second)
    {
        if (first < second)
        {
            return first;
        }

        return second;
    }
}
