using System.Text.Json.Nodes;

namespace Enrollment.Api.Tests;

public class ApiDocumentationTests : EnrollmentApiTestBase
{
    [Theory]
    [InlineData("post", "/api/enrollments")]
    [InlineData("put", "/api/enrollments/{id}")]
    public async Task OpenApiDocument_DescribesJsonFormAndMultipartBodies(string method, string path)
    {
        var operation = await GetOperationAsync(method, path);

        var contentTypes = operation["requestBody"]!["content"]!.AsObject().Select(entry => entry.Key);
        Assert.Equal(
            ["application/json", "application/x-www-form-urlencoded", "multipart/form-data"],
            contentTypes.Order());
    }

    [Fact]
    public async Task OpenApiDocument_RequiresTheBodyAndHasNoQueryParameters()
    {
        var operation = await GetOperationAsync("post", "/api/enrollments");

        Assert.True(operation["requestBody"]!["required"]!.GetValue<bool>());
        Assert.Empty(operation["parameters"]?.AsArray() ?? []);
    }

    [Fact]
    public async Task OpenApiDocument_ListsOnlyTheRealSearchParameters()
    {
        var operation = await GetOperationAsync("get", "/api/enrollments");

        var parameters = operation["parameters"]!.AsArray().Select(parameter => parameter!["name"]!.GetValue<string>());
        Assert.Equal(
            ["MajorCode", "Mode", "Page", "PageSize", "Search", "SortBy", "SortDirection", "Status"],
            parameters.Order());
    }

    [Theory]
    [InlineData("get", "/api/enrollments")]
    [InlineData("get", "/api/enrollments/{id}")]
    [InlineData("put", "/api/enrollments/{id}")]
    [InlineData("get", "/api/majors")]
    [InlineData("get", "/api/majors/{majorCode}/courses")]
    public async Task OpenApiDocument_DescribesTheSuccessResponse(string method, string path)
    {
        var operation = await GetOperationAsync(method, path);

        Assert.NotNull(operation["responses"]!["200"]);
    }

    [Fact]
    public async Task OpenApiDocument_OffersTheMajorCodesAsChoices()
    {
        var search = await GetOperationAsync("get", "/api/enrollments");
        var create = await GetOperationAsync("post", "/api/enrollments");

        var filterParameter = search["parameters"]!.AsArray()
            .Single(parameter => parameter!["name"]!.GetValue<string>() == "MajorCode");
        var filterChoices = filterParameter!["schema"]!["enum"]!.AsArray();

        var jsonBody = create["requestBody"]!["content"]!["application/json"]!;
        var majorCodeField = jsonBody["schema"]!["properties"]!["majorCode"]!;
        var formChoices = majorCodeField["enum"]!.AsArray();

        Assert.Contains("CS", filterChoices.Select(choice => choice!.GetValue<string>()));
        Assert.Equal(12, formChoices.Count);
    }

    private async Task<JsonNode> GetOperationAsync(string method, string path)
    {
        var json = await Client.GetStringAsync("/openapi/v1.json");
        var document = JsonNode.Parse(json)!;
        return document["paths"]![path]![method]!;
    }
}
