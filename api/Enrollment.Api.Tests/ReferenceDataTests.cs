using System.Net;
using System.Net.Http.Json;
using Enrollment.Api.Contracts;

namespace Enrollment.Api.Tests;

public class ReferenceDataTests : EnrollmentApiTestBase
{
    [Fact]
    public async Task Majors_AreListedByName()
    {
        var majors = await Client.GetFromJsonAsync<List<MajorResponse>>("/api/majors");

        Assert.Equal(12, majors!.Count);
        Assert.Equal(majors.Select(major => major.Name).Order(), majors.Select(major => major.Name));
        Assert.Contains(new MajorResponse("CS", "Computer Science"), majors);
    }

    [Fact]
    public async Task Courses_AreTheOnesThatCountTowardTheMajor()
    {
        var courses = await Client.GetFromJsonAsync<List<CourseResponse>>("/api/majors/CS/courses");

        var codes = courses!.Select(course => course.Code).ToList();
        Assert.Contains("CS340", codes);
        Assert.Contains("MATH101", codes);
        Assert.DoesNotContain("BIO101", codes);
        Assert.Equal(codes.Order(), codes);
    }

    [Fact]
    public async Task Courses_AcceptALowerCaseMajorCode()
    {
        var response = await Client.GetAsync("/api/majors/cs/courses");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Courses_ForAnUnknownMajor_ReturnsNotFound()
    {
        var response = await Client.GetAsync("/api/majors/NOPE/courses");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
