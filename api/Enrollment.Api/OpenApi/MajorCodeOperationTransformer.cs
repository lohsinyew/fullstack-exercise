using System.Text.Json.Nodes;
using Enrollment.Api.Data;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Enrollment.Api.OpenApi;

/// <summary>Documents the valid major codes, so Scalar shows them as a dropdown.</summary>
public class MajorCodeOperationTransformer : IOpenApiOperationTransformer
{
    private const string MajorCodeName = "majorCode";

    public Task TransformAsync(
        OpenApiOperation operation,
        OpenApiOperationTransformerContext context,
        CancellationToken cancellationToken)
    {
        foreach (var parameter in operation.Parameters?.OfType<OpenApiParameter>() ?? [])
        {
            if (IsMajorCode(parameter.Name))
            {
                parameter.Schema = CreateMajorCodeSchema();
            }
        }

        foreach (var mediaType in operation.RequestBody?.Content?.Values ?? [])
        {
            var fields = mediaType.Schema?.Properties;

            if (fields != null && fields.ContainsKey(MajorCodeName))
            {
                fields[MajorCodeName] = CreateMajorCodeSchema();
            }
        }

        return Task.CompletedTask;
    }

    private static bool IsMajorCode(string? parameterName)
    {
        return string.Equals(parameterName, MajorCodeName, StringComparison.OrdinalIgnoreCase);
    }

    private static OpenApiSchema CreateMajorCodeSchema()
    {
        var majorCodes = new List<JsonNode>();

        foreach (var major in ReferenceData.Majors)
        {
            majorCodes.Add(JsonValue.Create(major.Code)!);
        }

        return new OpenApiSchema { Type = JsonSchemaType.String, Enum = majorCodes };
    }
}
