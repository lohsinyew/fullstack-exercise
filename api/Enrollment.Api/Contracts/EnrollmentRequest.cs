using System.ComponentModel.DataAnnotations;
using Enrollment.Api.Binding;
using Enrollment.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Enrollment.Api.Contracts;

/// <summary>The fields to create or update an enrollment. The major and course are given by code.</summary>
[ModelBinder(typeof(EnrollmentRequestModelBinder))]
public class EnrollmentRequest
{
    public const int MaxTextLength = 200;
    public const int MaxCodeLength = 20;

    // Display names are used in validation messages.
    [Display(Name = "Student name")]
    [Required, StringLength(MaxTextLength)]
    public string? StudentName { get; init; }

    [Display(Name = "Email")]
    [Required, EmailAddress, StringLength(MaxTextLength)]
    public string? Email { get; init; }

    [Display(Name = "Major")]
    [Required, StringLength(MaxCodeLength)]
    public string? MajorCode { get; init; }

    [Display(Name = "Course")]
    [Required, StringLength(MaxCodeLength)]
    public string? CourseCode { get; init; }

    public EnrollmentStatus Status { get; init; } = EnrollmentStatus.Enrolled;
}
