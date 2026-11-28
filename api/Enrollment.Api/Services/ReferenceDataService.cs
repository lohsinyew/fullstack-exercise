using Enrollment.Api.Contracts;
using Enrollment.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace Enrollment.Api.Services;

public class ReferenceDataService(EnrollmentDbContext dbContext) : IReferenceDataService
{
    public async Task<IReadOnlyList<MajorResponse>> GetMajorsAsync(CancellationToken cancellationToken)
    {
        return await dbContext.Majors.AsNoTracking()
            .OrderBy(major => major.Name)
            .Select(major => new MajorResponse(major.Code, major.Name))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<CourseResponse>?> GetCoursesForMajorAsync(
        string majorCode,
        CancellationToken cancellationToken)
    {
        var code = majorCode.Trim().ToUpperInvariant();
        var major = await dbContext.Majors.AsNoTracking()
            .FirstOrDefaultAsync(m => m.Code == code, cancellationToken);
        if (major is null)
        {
            return null;
        }

        return await dbContext.MajorCourses.AsNoTracking()
            .Where(majorCourse => majorCourse.MajorId == major.Id)
            .OrderBy(majorCourse => majorCourse.Course.Code)
            .Select(majorCourse => new CourseResponse(majorCourse.Course.Code, majorCourse.Course.Title))
            .ToListAsync(cancellationToken);
    }
}
