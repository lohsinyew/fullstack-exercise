using System.Net;
using System.Text;
using Enrollment.Api.Models;

namespace Enrollment.Api.Tests;

public class CreateEnrollmentTests : EnrollmentApiTestBase
{
    private static readonly Dictionary<string, string> ValidFields = new()
    {
        ["studentName"] = "Ada Lovelace",
        ["email"] = "ada@university.edu",
        ["majorCode"] = "CS",
        ["courseCode"] = "CS340",
        ["status"] = "Waitlisted"
    };

    [Fact]
    public async Task Create_FromUrlEncodedForm_SavesEnrollment()
    {
        var response = await Client.PostAsync("/api/enrollments", new FormUrlEncodedContent(ValidFields));

        await AssertCreatedAdaLovelaceAsync(response);
    }

    [Fact]
    public async Task Create_FromMultipartFormData_SavesEnrollment()
    {
        var response = await Client.PostAsync("/api/enrollments", ToMultipart(ValidFields));

        await AssertCreatedAdaLovelaceAsync(response);
    }

    [Fact]
    public async Task Create_FromJson_SavesEnrollment()
    {
        const string json = """
            { "studentName": "Ada Lovelace", "email": "ada@university.edu",
              "majorCode": "CS", "courseCode": "CS340", "status": "Waitlisted" }
            """;

        var response = await Client.PostAsync("/api/enrollments", ToJson(json));

        await AssertCreatedAdaLovelaceAsync(response);
    }

    [Fact]
    public async Task Create_IgnoresTheQueryString()
    {
        var response = await Client.PostAsync(
            "/api/enrollments?studentName=Ada&email=ada@university.edu&majorCode=CS&courseCode=CS340", content: null);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Create_WithoutStatus_DefaultsToEnrolled()
    {
        var response = await Client.PostAsync("/api/enrollments", new FormUrlEncodedContent(Without("status")));

        var enrollment = await ReadEnrollmentAsync(response);
        Assert.Equal(EnrollmentStatus.Enrolled, enrollment.Status);
    }

    [Fact]
    public async Task Create_SetsCreatedAndModifiedDatesInUtc()
    {
        var response = await Client.PostAsync("/api/enrollments", new FormUrlEncodedContent(ValidFields));

        var enrollment = await ReadEnrollmentAsync(response);
        Assert.Equal(enrollment.CreatedDate, enrollment.ModifiedDate);
        Assert.Equal(DateTimeKind.Utc, enrollment.CreatedDate.Kind);
    }

    [Fact]
    public async Task Create_AcceptsLowerCaseCodes()
    {
        var fields = new Dictionary<string, string>(ValidFields) { ["majorCode"] = "cs", ["courseCode"] = "cs340" };

        var response = await Client.PostAsync("/api/enrollments", new FormUrlEncodedContent(fields));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Create_ForAnExistingStudent_AddsAnotherEnrollmentWithoutDuplicatingTheStudent()
    {
        await Client.PostAsync("/api/enrollments", new FormUrlEncodedContent(ValidFields));
        var second = new Dictionary<string, string>(ValidFields) { ["courseCode"] = "CS201" };

        var response = await Client.PostAsync("/api/enrollments", new FormUrlEncodedContent(second));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var page = await SearchAsync("search=ada@university.edu&mode=ExactMatch&sortBy=Course&sortDirection=Ascending");
        Assert.Equal(["CS201", "CS340"], page.Items.Select(e => e.CourseCode));
        Assert.Single(page.Items.Select(e => e.StudentName).Distinct());
    }

    [Fact]
    public async Task Create_ForAnExistingStudent_UpdatesTheirNameAndMajor()
    {
        await Client.PostAsync("/api/enrollments", new FormUrlEncodedContent(ValidFields));
        var changed = new Dictionary<string, string>(ValidFields)
        {
            ["studentName"] = "Ada King",
            ["majorCode"] = "MATH",
            ["courseCode"] = "MATH101"
        };

        var response = await Client.PostAsync("/api/enrollments", new FormUrlEncodedContent(changed));

        var enrollment = await ReadEnrollmentAsync(response);
        Assert.Equal("Ada King", enrollment.StudentName);
        Assert.Equal("Mathematics", enrollment.MajorName);
        var earlier = await SearchAsync("search=CS340");
        Assert.Equal("Ada King", earlier.Items.Single().StudentName);
    }

    [Fact]
    public async Task Create_TheSameEnrollmentTwice_ReturnsConflict()
    {
        await Client.PostAsync("/api/enrollments", new FormUrlEncodedContent(ValidFields));

        var response = await Client.PostAsync("/api/enrollments", new FormUrlEncodedContent(ValidFields));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Contains("already enrolled", await response.Content.ReadAsStringAsync());
    }

    [Theory]
    [InlineData("majorCode", "NOPE", "Unknown major code")]
    [InlineData("courseCode", "NOPE999", "Unknown course code")]
    [InlineData("courseCode", "BIO101", "does not count toward")]
    public async Task Create_WithInvalidMajorOrCourse_ReturnsBadRequestWithAReason(string field, string value, string reason)
    {
        var fields = new Dictionary<string, string>(ValidFields) { [field] = value };

        var response = await Client.PostAsync("/api/enrollments", new FormUrlEncodedContent(fields));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains(reason, await response.Content.ReadAsStringAsync());
    }

    [Theory]
    [InlineData("studentName", "Student name")]
    [InlineData("email", "Email")]
    [InlineData("majorCode", "Major")]
    [InlineData("courseCode", "Course")]
    public async Task Create_WithMissingRequiredField_ReturnsBadRequestNamingTheFieldByItsLabel(string missingField, string label)
    {
        var response = await Client.PostAsync("/api/enrollments", new FormUrlEncodedContent(Without(missingField)));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains($"The {label} field is required.", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Create_WithInvalidEmail_ReturnsBadRequest()
    {
        var fields = new Dictionary<string, string>(ValidFields) { ["email"] = "not-an-email" };

        var response = await Client.PostAsync("/api/enrollments", new FormUrlEncodedContent(fields));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Create_WithUnknownStatus_ReturnsBadRequest()
    {
        var fields = new Dictionary<string, string>(ValidFields) { ["status"] = "Graduated" };

        var response = await Client.PostAsync("/api/enrollments", new FormUrlEncodedContent(fields));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Create_WithMalformedJson_ReturnsBadRequest()
    {
        var response = await Client.PostAsync("/api/enrollments", ToJson("{ not json"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Create_WithUnsupportedContentType_ReturnsUnsupportedMediaType()
    {
        var response = await Client.PostAsync(
            "/api/enrollments", new StringContent("<xml/>", Encoding.UTF8, "application/xml"));

        Assert.Equal(HttpStatusCode.UnsupportedMediaType, response.StatusCode);
    }

    private static Dictionary<string, string> Without(string fieldName)
    {
        var fields = new Dictionary<string, string>(ValidFields);
        fields.Remove(fieldName);
        return fields;
    }

    private static StringContent ToJson(string json)
    {
        return new StringContent(json, Encoding.UTF8, "application/json");
    }

    private static MultipartFormDataContent ToMultipart(Dictionary<string, string> fields)
    {
        var multipartContent = new MultipartFormDataContent();
        foreach (var (name, value) in fields)
        {
            multipartContent.Add(new StringContent(value), name);
        }

        return multipartContent;
    }

    private static async Task AssertCreatedAdaLovelaceAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var enrollment = await ReadEnrollmentAsync(response);
        Assert.Equal("Ada Lovelace", enrollment.StudentName);
        Assert.Equal("ada@university.edu", enrollment.Email);
        Assert.Equal("CS", enrollment.MajorCode);
        Assert.Equal("Computer Science", enrollment.MajorName);
        Assert.Equal("CS340", enrollment.CourseCode);
        Assert.Equal("Database Systems", enrollment.CourseTitle);
        Assert.Equal(EnrollmentStatus.Waitlisted, enrollment.Status);
        Assert.EndsWith($"/api/enrollments/{enrollment.Id}", response.Headers.Location!.AbsolutePath);
    }
}
