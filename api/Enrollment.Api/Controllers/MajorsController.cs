using Enrollment.Api.Contracts;
using Enrollment.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Enrollment.Api.Controllers;

[ApiController]
[Route("api/majors")]
public class MajorsController(IReferenceDataService referenceDataService) : ControllerBase
{
    /// <summary>Lists the majors, ordered by name.</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<MajorResponse>>> GetMajors(CancellationToken cancellationToken)
    {
        return Ok(await referenceDataService.GetMajorsAsync(cancellationToken));
    }

    /// <summary>Lists the courses that count toward a major.</summary>
    [HttpGet("{majorCode}/courses")]
    [ProducesResponseType<IReadOnlyList<CourseResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<CourseResponse>>> GetCourses(
        string majorCode,
        CancellationToken cancellationToken)
    {
        var courses = await referenceDataService.GetCoursesForMajorAsync(majorCode, cancellationToken);
        return courses is null ? NotFound() : Ok(courses);
    }
}
