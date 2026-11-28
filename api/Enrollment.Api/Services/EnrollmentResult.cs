using Enrollment.Api.Contracts;

namespace Enrollment.Api.Services;

public enum EnrollmentFailure
{
    NotFound,

    Invalid,

    Conflict
}

public record EnrollmentError(EnrollmentFailure Kind, string Field, string Message);

/// <summary>Either the saved enrollment or the reason it was refused.</summary>
public class EnrollmentResult
{
    public EnrollmentResponse? Enrollment { get; private init; }

    public EnrollmentError? Error { get; private init; }

    public static EnrollmentResult Success(EnrollmentResponse enrollment)
    {
        return new EnrollmentResult { Enrollment = enrollment };
    }

    public static EnrollmentResult Failure(EnrollmentError error)
    {
        return new EnrollmentResult { Error = error };
    }
}
