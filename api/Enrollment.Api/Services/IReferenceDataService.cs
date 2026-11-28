using Enrollment.Api.Contracts;

namespace Enrollment.Api.Services;

public interface IReferenceDataService
{
    Task<IReadOnlyList<MajorResponse>> GetMajorsAsync(CancellationToken cancellationToken);

    /// <returns>The major's courses, or null when the major does not exist.</returns>
    Task<IReadOnlyList<CourseResponse>?> GetCoursesForMajorAsync(string majorCode, CancellationToken cancellationToken);
}
