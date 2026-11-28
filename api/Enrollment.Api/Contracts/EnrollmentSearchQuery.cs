using System.ComponentModel.DataAnnotations;
using Enrollment.Api.Models;

namespace Enrollment.Api.Contracts;

public class EnrollmentSearchQuery : IValidatableObject
{
    public const int MinSearchLength = 3;
    public const int MaxSearchLength = 100;
    public const int MaxPageSize = 100;

    /// <summary>Keeps (page - 1) * page size inside the range of an int.</summary>
    public const int MaxPage = 100_000;

    private readonly string? search;
    private readonly string? majorCode;

    /// <summary>Optional. Trimmed; blank means no search. Must be 3 to 100 characters.</summary>
    public string? Search
    {
        get { return search; }
        init { search = TrimToNull(value); }
    }

    public SearchMode Mode { get; init; } = SearchMode.Contains;

    public EnrollmentStatus? Status { get; init; }

    /// <summary>Optional major code, for example "CS". Trimmed; blank means no filter.</summary>
    [Display(Name = "Major")]
    [StringLength(EnrollmentRequest.MaxCodeLength)]
    public string? MajorCode
    {
        get { return majorCode; }
        init { majorCode = TrimToNull(value); }
    }

    public EnrollmentSortField SortBy { get; init; } = EnrollmentSortField.CreatedDate;

    public SortDirection SortDirection { get; init; } = SortDirection.Descending;

    [Range(1, MaxPage)]
    public int Page { get; init; } = 1;

    [Display(Name = "Page size")]
    [Range(1, MaxPageSize)]
    public int PageSize { get; init; } = 10;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Search != null && Search.Length < MinSearchLength)
        {
            yield return new ValidationResult(
                $"Search must be at least {MinSearchLength} characters.",
                [nameof(Search)]);
        }

        if (Search != null && Search.Length > MaxSearchLength)
        {
            yield return new ValidationResult(
                $"Search must be at most {MaxSearchLength} characters.",
                [nameof(Search)]);
        }
    }

    private static string? TrimToNull(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        return text.Trim();
    }
}
