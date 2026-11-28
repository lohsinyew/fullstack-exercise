using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Text.Json.Nodes;
using Enrollment.Api.Contracts;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Enrollment.Api.OpenApi;

/// <summary>Documents the JSON, urlencoded and multipart bodies.</summary>
public class EnrollmentRequestOperationTransformer : IOpenApiOperationTransformer
{
    private static readonly string[] BodyContentTypes =
        ["application/json", "application/x-www-form-urlencoded", "multipart/form-data"];

    public Task TransformAsync(
        OpenApiOperation operation,
        OpenApiOperationTransformerContext context,
        CancellationToken cancellationToken)
    {
        if (!TakesEnrollmentRequest(context))
        {
            return Task.CompletedTask;
        }

        var fields = typeof(EnrollmentRequest).GetProperties(BindingFlags.Public | BindingFlags.Instance);

        // Remove the placeholder "request" parameter.
        RemovePlaceholderParameter(operation);

        var content = new Dictionary<string, OpenApiMediaType>();

        foreach (var contentType in BodyContentTypes)
        {
            var mediaType = new OpenApiMediaType { Schema = CreateRequestSchema(fields) };

            if (contentType == "application/json")
            {
                mediaType.Example = CreateJsonExample();
            }

            content[contentType] = mediaType;
        }

        operation.RequestBody = new OpenApiRequestBody
        {
            Required = true,
            Description = "The enrollment details, as JSON, urlencoded form data or multipart form data.",
            Content = content
        };

        return Task.CompletedTask;
    }

    private static bool TakesEnrollmentRequest(OpenApiOperationTransformerContext context)
    {
        foreach (var parameter in context.Description.ParameterDescriptions)
        {
            if (parameter.Type == typeof(EnrollmentRequest))
            {
                return true;
            }
        }

        return false;
    }

    private static void RemovePlaceholderParameter(OpenApiOperation operation)
    {
        var parameters = new List<IOpenApiParameter>();

        foreach (var parameter in operation.Parameters ?? [])
        {
            if (parameter.Name != "request")
            {
                parameters.Add(parameter);
            }
        }

        operation.Parameters = parameters;
    }

    private static OpenApiSchema CreateRequestSchema(PropertyInfo[] fields)
    {
        var properties = new Dictionary<string, IOpenApiSchema>();
        var requiredFieldNames = new HashSet<string>();

        foreach (var field in fields)
        {
            var fieldName = ToCamelCase(field.Name);
            properties[fieldName] = CreateFieldSchema(field);

            if (IsRequired(field))
            {
                requiredFieldNames.Add(fieldName);
            }
        }

        return new OpenApiSchema
        {
            Type = JsonSchemaType.Object,
            Properties = properties,
            Required = requiredFieldNames
        };
    }

    private static OpenApiSchema CreateFieldSchema(PropertyInfo field)
    {
        var schema = new OpenApiSchema { Type = JsonSchemaType.String };

        if (field.PropertyType.IsEnum)
        {
            schema.Enum = ToJsonValues(Enum.GetNames(field.PropertyType));
        }

        return schema;
    }

    private static List<JsonNode> ToJsonValues(IEnumerable<string> values)
    {
        var jsonValues = new List<JsonNode>();

        foreach (var value in values)
        {
            jsonValues.Add(JsonValue.Create(value)!);
        }

        return jsonValues;
    }

    private static JsonNode CreateJsonExample()
    {
        return new JsonObject
        {
            ["studentName"] = "Ada Lovelace",
            ["email"] = "ada@university.edu",
            ["majorCode"] = "CS",
            ["courseCode"] = "CS340",
            ["status"] = "Enrolled"
        };
    }

    private static bool IsRequired(PropertyInfo field)
    {
        return field.GetCustomAttribute<RequiredAttribute>() is not null;
    }

    private static string ToCamelCase(string name)
    {
        return char.ToLowerInvariant(name[0]) + name[1..];
    }
}
