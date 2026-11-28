using System.Net;
using System.Net.Http.Json;
using Enrollment.Api.Models;

namespace Enrollment.Api.Tests;

public class UpdateEnrollmentTests : EnrollmentApiTestBase
{
    private const string AliceEmail = "alice@university.edu";

    [Fact]
    public async Task Update_ChangesCourseStatusAndStudentDetailsAndRefreshesModifiedDate()
    {
        var existing = NewEnrollment("Alice Adams", email: AliceEmail);
        AddEnrollments(existing);
        var changes = Body(studentName: "Alice Archer", majorCode: "MATH", courseCode: "MATH101", status: "Dropped");

        var response = await PutAsync(existing.Id, changes);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var updated = await ReadEnrollmentAsync(response);
        Assert.Equal("Alice Archer", updated.StudentName);
        Assert.Equal("Mathematics", updated.MajorName);
        Assert.Equal("MATH101", updated.CourseCode);
        Assert.Equal(EnrollmentStatus.Dropped, updated.Status);
        Assert.Equal(existing.CreatedDate, updated.CreatedDate);
        Assert.True(updated.ModifiedDate > updated.CreatedDate);
    }

    [Fact]
    public async Task Update_UnknownId_ReturnsNotFound()
    {
        var response = await PutAsync(999, Body());

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Update_ChangingTheEmail_ReturnsBadRequest()
    {
        var existing = NewEnrollment("Alice Adams", email: AliceEmail);
        AddEnrollments(existing);

        var response = await PutAsync(existing.Id, Body(email: "other@university.edu"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("email", await response.Content.ReadAsStringAsync(), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Update_ToACourseOutsideTheMajor_ReturnsBadRequest()
    {
        var existing = NewEnrollment("Alice Adams", email: AliceEmail);
        AddEnrollments(existing);

        var response = await PutAsync(existing.Id, Body(majorCode: "CS", courseCode: "BIO101"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Update_ToACourseTheStudentIsAlreadyIn_ReturnsConflict()
    {
        AddEnrollments(NewEnrollment("Alice Adams", courseCode: "CS340", email: AliceEmail));
        var secondEnrollment = await Client.PostAsJsonAsync("/api/enrollments", Body(courseCode: "CS201"));
        var secondEnrollmentId = (await ReadEnrollmentAsync(secondEnrollment)).Id;

        var response = await PutAsync(secondEnrollmentId, Body(courseCode: "CS340"));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    private async Task<HttpResponseMessage> PutAsync(int id, object body)
    {
        return await Client.PutAsJsonAsync($"/api/enrollments/{id}", body);
    }

    /// <summary>A request body for Alice Adams. Tests pass only the values that differ.</summary>
    private static object Body(
        string studentName = "Alice Adams",
        string email = AliceEmail,
        string majorCode = "CS",
        string courseCode = "CS340",
        string status = "Enrolled")
    {
        return new { studentName, email, majorCode, courseCode, status };
    }
}
