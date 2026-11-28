using Enrollment.Api.Models;

namespace Enrollment.Api.Contracts;

public record EnrollmentResponse(
    int Id,
    string StudentName,
    string Email,
    string MajorCode,
    string MajorName,
    string CourseCode,
    string CourseTitle,
    EnrollmentStatus Status,
    DateTime CreatedDate,
    DateTime ModifiedDate);
