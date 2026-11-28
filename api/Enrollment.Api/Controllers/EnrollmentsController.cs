using Enrollment.Api.Contracts;
using Enrollment.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Enrollment.Api.Controllers;

[ApiController]
[Route("api/enrollments")]
public class EnrollmentsController(IEnrollmentService enrollmentService) : ControllerBase
{
    /// <summary>Searches, filters, sorts and pages enrollments.</summary>
    [HttpGet]
    [ProducesResponseType<PagedResult<EnrollmentResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<EnrollmentResponse>>> Search(
        [FromQuery] EnrollmentSearchQuery query,
        CancellationToken cancellationToken)
    {
        return await enrollmentService.SearchAsync(query, cancellationToken);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<EnrollmentResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EnrollmentResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var enrollment = await enrollmentService.GetByIdAsync(id, cancellationToken);
        return enrollment is null ? NotFound() : enrollment;
    }

    /// <summary>Enrolls a student. The body is JSON or form data. An existing student (matched by email) gets their name and major updated.</summary>
    [HttpPost]
    [Consumes("application/json", "application/x-www-form-urlencoded", "multipart/form-data")]
    [ProducesResponseType<EnrollmentResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<EnrollmentResponse>> Create(
        EnrollmentRequest request,
        CancellationToken cancellationToken)
    {
        var result = await enrollmentService.CreateAsync(request, cancellationToken);
        var createdEnrollment = result.Enrollment;

        if (createdEnrollment != null)
        {
            return CreatedAtAction(nameof(GetById), new { id = createdEnrollment.Id }, createdEnrollment);
        }

        return ToProblem(result.Error!);
    }

    /// <summary>Changes the course, status, and the student's name and major. The email cannot change.</summary>
    [HttpPut("{id:int}")]
    [Consumes("application/json", "application/x-www-form-urlencoded", "multipart/form-data")]
    [ProducesResponseType<EnrollmentResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<EnrollmentResponse>> Update(
        int id,
        EnrollmentRequest request,
        CancellationToken cancellationToken)
    {
        var result = await enrollmentService.UpdateAsync(id, request, cancellationToken);
        var updatedEnrollment = result.Enrollment;

        if (updatedEnrollment != null)
        {
            return updatedEnrollment;
        }

        return ToProblem(result.Error!);
    }

    private ActionResult ToProblem(EnrollmentError error)
    {
        switch (error.Kind)
        {
            case EnrollmentFailure.NotFound:
                return NotFound();
            case EnrollmentFailure.Conflict:
                return Problem(title: error.Message, statusCode: StatusCodes.Status409Conflict);
            default:
                ModelState.AddModelError(error.Field, error.Message);
                return ValidationProblem(ModelState);
        }
    }
}
