using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Enrollment.Api.Data;

/// <summary>Marks DateTime values read from SQL Server as UTC.</summary>
public class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
    value => value,
    value => DateTime.SpecifyKind(value, DateTimeKind.Utc));
