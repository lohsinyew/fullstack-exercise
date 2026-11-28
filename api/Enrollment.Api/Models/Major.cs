namespace Enrollment.Api.Models;

public class Major
{
    public int Id { get; set; }

    public required string Code { get; set; }

    public required string Name { get; set; }
}
