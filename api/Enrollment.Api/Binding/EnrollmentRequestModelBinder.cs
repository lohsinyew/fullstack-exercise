using System.Text.Json;
using Enrollment.Api.Contracts;
using Enrollment.Api.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Enrollment.Api.Binding;

/// <summary>Reads an enrollment from a JSON or form body.</summary>
public class EnrollmentRequestModelBinder : IModelBinder
{
    public async Task BindModelAsync(ModelBindingContext bindingContext)
    {
        var request = bindingContext.HttpContext.Request;
        var fields = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        if (request.HasJsonContentType())
        {
            var jsonFields = await TryReadJsonFieldsAsync(request, bindingContext);
            if (jsonFields is null)
            {
                bindingContext.Result = ModelBindingResult.Failed();
                return;
            }

            AddFields(fields, jsonFields);
        }

        if (request.HasFormContentType)
        {
            var form = await request.ReadFormAsync(bindingContext.HttpContext.RequestAborted);

            foreach (var field in form)
            {
                fields[field.Key] = field.Value.ToString();
            }
        }

        var enrollmentRequest = CreateRequest(fields, bindingContext.ModelState);
        bindingContext.Result = ModelBindingResult.Success(enrollmentRequest);
    }

    private static EnrollmentRequest CreateRequest(
        Dictionary<string, string> fields,
        ModelStateDictionary modelState)
    {
        return new EnrollmentRequest
        {
            StudentName = fields.GetValueOrDefault(nameof(EnrollmentRequest.StudentName)),
            Email = fields.GetValueOrDefault(nameof(EnrollmentRequest.Email)),
            MajorCode = fields.GetValueOrDefault(nameof(EnrollmentRequest.MajorCode)),
            CourseCode = fields.GetValueOrDefault(nameof(EnrollmentRequest.CourseCode)),
            Status = ParseStatus(fields.GetValueOrDefault(nameof(EnrollmentRequest.Status)), modelState)
        };
    }

    private static EnrollmentStatus ParseStatus(string? statusText, ModelStateDictionary modelState)
    {
        if (string.IsNullOrWhiteSpace(statusText))
        {
            return EnrollmentStatus.Enrolled;
        }

        var isValidName = Enum.TryParse<EnrollmentStatus>(statusText, ignoreCase: true, out var status)
                          && Enum.IsDefined(status);
        if (!isValidName)
        {
            var allowedValues = string.Join(", ", Enum.GetNames<EnrollmentStatus>());
            modelState.AddModelError(nameof(EnrollmentRequest.Status), $"Status must be one of: {allowedValues}.");
        }

        return status;
    }

    private static async Task<List<KeyValuePair<string, string>>?> TryReadJsonFieldsAsync(
        HttpRequest request,
        ModelBindingContext bindingContext)
    {
        try
        {
            using var document = await JsonDocument.ParseAsync(
                request.Body,
                cancellationToken: bindingContext.HttpContext.RequestAborted);

            if (document.RootElement.ValueKind != JsonValueKind.Object)
            {
                bindingContext.ModelState.AddModelError(string.Empty, "The JSON body must be an object.");
                return null;
            }

            var jsonFields = new List<KeyValuePair<string, string>>();

            foreach (var property in document.RootElement.EnumerateObject())
            {
                if (IsSimpleValue(property.Value))
                {
                    jsonFields.Add(KeyValuePair.Create(property.Name, ToText(property.Value)));
                }
            }

            return jsonFields;
        }
        catch (JsonException)
        {
            bindingContext.ModelState.AddModelError(string.Empty, "The request body is not valid JSON.");
            return null;
        }
    }

    private static bool IsSimpleValue(JsonElement value)
    {
        return value.ValueKind != JsonValueKind.Null
            && value.ValueKind != JsonValueKind.Object
            && value.ValueKind != JsonValueKind.Array;
    }

    private static string ToText(JsonElement value)
    {
        if (value.ValueKind == JsonValueKind.String)
        {
            return value.GetString() ?? string.Empty;
        }

        return value.GetRawText();
    }

    private static void AddFields(
        Dictionary<string, string> fields,
        IEnumerable<KeyValuePair<string, string>> newFields)
    {
        foreach (var (name, value) in newFields)
        {
            fields[name] = value;
        }
    }
}
