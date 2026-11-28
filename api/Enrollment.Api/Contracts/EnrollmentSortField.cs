namespace Enrollment.Api.Contracts;

public enum EnrollmentSortField
{
    StudentName,
    Email,

    /// <summary>Sorts by course code.</summary>
    Course,
    CreatedDate,
    ModifiedDate
}
