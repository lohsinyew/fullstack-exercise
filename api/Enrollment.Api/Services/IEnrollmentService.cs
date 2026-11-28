using Enrollment.Api.Contracts;

namespace Enrollment.Api.Services;

public interface IEnrollmentService
{
    Task<PagedResult<EnrollmentResponse>> SearchAsync(EnrollmentSearchQuery query, CancellationToken cancellationToken);

    Task<EnrollmentResponse?> GetByIdAsync(int id, CancellationToken cancellationToken);

    /// <summary>Enrolls the student, found by email or created. An existing student's name and major are updated.</summary>
    Task<EnrollmentResult> CreateAsync(EnrollmentRequest request, CancellationToken cancellationToken);

    /// <summary>Changes the course, status, and the student's name and major. The email cannot change.</summary>
    Task<EnrollmentResult> UpdateAsync(int id, EnrollmentRequest request, CancellationToken cancellationToken);
}
