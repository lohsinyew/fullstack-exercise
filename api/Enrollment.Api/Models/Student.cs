namespace Enrollment.Api.Models;

public class Student
{
    public int Id { get; set; }

    public required string FullName { get; set; }

    public required string Email { get; set; }

    public int MajorId { get; set; }

    public Major Major { get; set; } = null!;

    public DateTime CreatedDate { get; set; }

    public DateTime ModifiedDate { get; set; }
}
