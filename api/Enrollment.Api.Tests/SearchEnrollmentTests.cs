using System.Net;
using Enrollment.Api.Contracts;
using Enrollment.Api.Models;

namespace Enrollment.Api.Tests;

public class SearchEnrollmentTests : EnrollmentApiTestBase
{
    [Fact]
    public async Task Search_WithoutTerm_ReturnsEveryEnrollment()
    {
        AddEnrollments(NewEnrollment("Alice Adams"), NewEnrollment("Bob Brown"));

        var page = await SearchAsync(string.Empty);

        Assert.Equal(2, page.TotalCount);
    }

    [Theory]
    [InlineData("a")]
    [InlineData("ab")]
    [InlineData("  ab  ")]
    public async Task Search_WithFewerThanThreeCharacters_ReturnsBadRequest(string term)
    {
        var response = await Client.GetAsync($"/api/enrollments?search={Uri.EscapeDataString(term)}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Search_WithTermLongerThanTheLimit_ReturnsBadRequest()
    {
        var tooLongTerm = new string('a', EnrollmentSearchQuery.MaxSearchLength + 1);

        var response = await Client.GetAsync($"/api/enrollments?search={tooLongTerm}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData("' OR 1=1 --")]
    [InlineData("'; DROP TABLE Enrollments;--")]
    [InlineData("%%%")]
    [InlineData("___")]
    public async Task Search_WithSqlOrWildcardCharacters_TreatsThemAsPlainText(string hostileTerm)
    {
        AddEnrollments(NewEnrollment("Alice Adams"));

        var page = await SearchAsync($"search={Uri.EscapeDataString(hostileTerm)}");

        Assert.Equal(0, page.TotalCount);
        Assert.Equal(1, (await SearchAsync(string.Empty)).TotalCount);
    }

    [Fact]
    public async Task Search_Contains_MatchesPartOfName()
    {
        AddEnrollments(NewEnrollment("Alice Adams"), NewEnrollment("Bob Brown"));

        var page = await SearchAsync("search=lic&mode=Contains");

        Assert.Equal(["Alice Adams"], page.Items.Select(e => e.StudentName));
    }

    [Fact]
    public async Task Search_Contains_IsTheDefaultMode()
    {
        AddEnrollments(NewEnrollment("Alice Adams"), NewEnrollment("Bob Brown"));

        var page = await SearchAsync("search=lic");

        Assert.Single(page.Items);
    }

    [Fact]
    public async Task Search_ExactMatch_RequiresTheWholeValue()
    {
        AddEnrollments(NewEnrollment("Alice Adams"), NewEnrollment("Bob Brown"));

        var partialMatch = await SearchAsync("search=Alice&mode=ExactMatch");
        var fullMatch = await SearchAsync("search=Alice%20Adams&mode=ExactMatch");

        Assert.Empty(partialMatch.Items);
        Assert.Single(fullMatch.Items);
    }

    [Fact]
    public async Task Search_AlsoMatchesEmailCourseTitleAndCourseCode()
    {
        AddEnrollments(
            NewEnrollment("Alice Adams", courseCode: "CS201", email: "alice@university.edu"),
            NewEnrollment("Bob Brown", courseCode: "CS340", email: "bob.data@university.edu"),
            NewEnrollment("Cara Cole", courseCode: "CS410", email: "cara@university.edu"));

        var byTitle = await SearchAsync("search=Structures");
        var byCode = await SearchAsync("search=CS410");
        var byEmail = await SearchAsync("search=bob.data");

        Assert.Equal(["Alice Adams"], byTitle.Items.Select(e => e.StudentName));
        Assert.Equal(["Cara Cole"], byCode.Items.Select(e => e.StudentName));
        Assert.Equal(["Bob Brown"], byEmail.Items.Select(e => e.StudentName));
    }

    [Fact]
    public async Task Filter_ByStatus_ReturnsOnlyThatStatus()
    {
        AddEnrollments(
            NewEnrollment("Alice", status: EnrollmentStatus.Enrolled),
            NewEnrollment("Bob", status: EnrollmentStatus.Dropped),
            NewEnrollment("Cara", status: EnrollmentStatus.Dropped));

        var page = await SearchAsync("status=Dropped&sortBy=StudentName&sortDirection=Ascending");

        Assert.Equal(["Bob", "Cara"], page.Items.Select(e => e.StudentName));
        Assert.Equal(2, page.TotalCount);
    }

    [Fact]
    public async Task Filter_ByMajorCode_ReturnsOnlyThatMajor()
    {
        AddEnrollments(
            NewEnrollment("Alice", courseCode: "BIO101", majorCode: "BIO"),
            NewEnrollment("Bob", courseCode: "CHEM101", majorCode: "CHEM"));

        var page = await SearchAsync("majorCode=BIO");

        Assert.Equal(["Alice"], page.Items.Select(e => e.StudentName));
    }

    [Fact]
    public async Task Filter_CombinesWithSearchAndEachOther()
    {
        AddEnrollments(
            NewEnrollment("Alice Adams", courseCode: "BIO101", majorCode: "BIO", status: EnrollmentStatus.Enrolled),
            NewEnrollment("Alice Archer", courseCode: "BIO101", majorCode: "BIO", status: EnrollmentStatus.Dropped),
            NewEnrollment("Alice Avery", courseCode: "CHEM101", majorCode: "CHEM", status: EnrollmentStatus.Dropped));

        var page = await SearchAsync("search=Alice&status=Dropped&majorCode=BIO");

        Assert.Equal(["Alice Archer"], page.Items.Select(e => e.StudentName));
    }

    [Fact]
    public async Task Filter_BlankValues_AreIgnored()
    {
        AddEnrollments(NewEnrollment("Alice"), NewEnrollment("Bob"));

        var page = await SearchAsync("majorCode=%20%20&status=");

        Assert.Equal(2, page.TotalCount);
    }

    [Fact]
    public async Task Filter_WithMajorCodeLongerThanTheLimit_ReturnsBadRequest()
    {
        var tooLongCode = new string('a', EnrollmentRequest.MaxCodeLength + 1);

        var response = await Client.GetAsync($"/api/enrollments?majorCode={tooLongCode}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Search_ReturnsStudentMajorAndCourseDetails()
    {
        AddEnrollments(NewEnrollment("Alice Adams", courseCode: "CS340", email: "alice@university.edu"));

        var enrollment = (await SearchAsync(string.Empty)).Items.Single();

        Assert.Equal("alice@university.edu", enrollment.Email);
        Assert.Equal(("CS", "Computer Science"), (enrollment.MajorCode, enrollment.MajorName));
        Assert.Equal(("CS340", "Database Systems"), (enrollment.CourseCode, enrollment.CourseTitle));
        Assert.Equal(DateTimeKind.Utc, enrollment.CreatedDate.Kind);
    }

    [Fact]
    public async Task Search_SortsByStudentNameInBothDirections()
    {
        AddEnrollments(NewEnrollment("Bob"), NewEnrollment("Cara"), NewEnrollment("Alice"));

        var ascending = await SearchAsync("sortBy=StudentName&sortDirection=Ascending");
        var descending = await SearchAsync("sortBy=StudentName&sortDirection=Descending");

        Assert.Equal(["Alice", "Bob", "Cara"], ascending.Items.Select(e => e.StudentName));
        Assert.Equal(["Cara", "Bob", "Alice"], descending.Items.Select(e => e.StudentName));
    }

    [Fact]
    public async Task Search_SortsByCourseCode()
    {
        AddEnrollments(
            NewEnrollment("Alice", courseCode: "CS410"),
            NewEnrollment("Bob", courseCode: "CS201"),
            NewEnrollment("Cara", courseCode: "CS340"));

        var page = await SearchAsync("sortBy=Course&sortDirection=Ascending");

        Assert.Equal(["Bob", "Cara", "Alice"], page.Items.Select(e => e.StudentName));
    }

    [Fact]
    public async Task Search_SortsByCreatedDate()
    {
        AddEnrollments(
            NewEnrollment("Newest", createdDate: new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc)),
            NewEnrollment("Oldest", createdDate: new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)));

        var page = await SearchAsync("sortBy=CreatedDate&sortDirection=Ascending");

        Assert.Equal(["Oldest", "Newest"], page.Items.Select(e => e.StudentName));
    }

    [Fact]
    public async Task Search_SortsByModifiedDate()
    {
        var january = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        AddEnrollments(
            NewEnrollment("EditedLast", createdDate: january, modifiedDate: january.AddDays(30)),
            NewEnrollment("EditedFirst", createdDate: january, modifiedDate: january.AddDays(1)));

        var page = await SearchAsync("sortBy=ModifiedDate&sortDirection=Descending");

        Assert.Equal(["EditedLast", "EditedFirst"], page.Items.Select(e => e.StudentName));
    }

    [Fact]
    public async Task Search_Paging_ReturnsRequestedPageAndTotalCount()
    {
        AddEnrollments(Enumerable.Range(1, 25).Select(n => NewEnrollment($"Student {n:00}")).ToArray());

        var secondPage = await SearchAsync("sortBy=StudentName&sortDirection=Ascending&page=2&pageSize=10");
        var lastPage = await SearchAsync("sortBy=StudentName&sortDirection=Ascending&page=3&pageSize=10");

        Assert.Equal(25, secondPage.TotalCount);
        Assert.Equal(10, secondPage.Items.Count);
        Assert.Equal("Student 11", secondPage.Items[0].StudentName);
        Assert.Equal(5, lastPage.Items.Count);
    }

    [Theory]
    [InlineData("page=0")]
    [InlineData("page=2147483647&pageSize=100")]
    [InlineData("page=100001")]
    [InlineData("pageSize=0")]
    [InlineData("pageSize=101")]
    [InlineData("sortBy=Password")]
    [InlineData("mode=Fuzzy")]
    [InlineData("status=Graduated")]
    public async Task Search_WithInvalidOptions_ReturnsBadRequest(string queryString)
    {
        var response = await Client.GetAsync($"/api/enrollments?{queryString}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
