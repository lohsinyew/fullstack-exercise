using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Enrollment.Api.Contracts;
using Enrollment.Api.Data;
using Enrollment.Api.Models;
using Microsoft.Extensions.DependencyInjection;

namespace Enrollment.Api.Tests;

/// <summary>A fresh database per test class, with helpers to add and read enrollments.</summary>
public abstract class EnrollmentApiTestBase : IDisposable
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly EnrollmentApiFactory factory = new();

    protected EnrollmentApiTestBase()
    {
        Client = factory.CreateClient();
        CreateDatabase();
    }

    protected HttpClient Client { get; }

    protected void AddEnrollments(params StudentEnrollment[] enrollments)
    {
        using var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<EnrollmentDbContext>();
        dbContext.Enrollments.AddRange(enrollments);
        dbContext.SaveChanges();
    }

    /// <summary>Builds an enrollment for a new student. The defaults (CS, CS340) are a valid pair.</summary>
    protected static StudentEnrollment NewEnrollment(
        string studentName,
        string courseCode = "CS340",
        string? email = null,
        DateTime? createdDate = null,
        DateTime? modifiedDate = null,
        string majorCode = "CS",
        EnrollmentStatus status = EnrollmentStatus.Enrolled)
    {
        var created = createdDate ?? new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var student = new Student
        {
            FullName = studentName,
            Email = email ?? $"{studentName.Replace(' ', '.').ToLowerInvariant()}@university.edu",
            MajorId = ReferenceData.MajorIdByCode(majorCode),
            CreatedDate = created,
            ModifiedDate = created
        };

        return new StudentEnrollment
        {
            Student = student,
            CourseId = ReferenceData.CourseIdByCode(courseCode),
            StatusId = status,
            CreatedDate = created,
            ModifiedDate = modifiedDate ?? created
        };
    }

    protected async Task<PagedResult<EnrollmentResponse>> SearchAsync(string queryString)
    {
        var page = await Client.GetFromJsonAsync<PagedResult<EnrollmentResponse>>(
            $"/api/enrollments?{queryString}", JsonOptions);
        return page!;
    }

    protected static async Task<EnrollmentResponse> ReadEnrollmentAsync(HttpResponseMessage response)
    {
        var enrollment = await response.Content.ReadFromJsonAsync<EnrollmentResponse>(JsonOptions);
        return enrollment!;
    }

    public void Dispose()
    {
        Client.Dispose();
        factory.Dispose();
        GC.SuppressFinalize(this);
    }

    private void CreateDatabase()
    {
        using var scope = factory.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<EnrollmentDbContext>().Database.EnsureCreated();
    }
}
