namespace Enrollment.Api.Models;

/// <summary>The numbers are the keys in the Statuses table. Never change them.</summary>
public enum EnrollmentStatus
{
    Enrolled = 1,
    Waitlisted = 2,
    Dropped = 3
}
