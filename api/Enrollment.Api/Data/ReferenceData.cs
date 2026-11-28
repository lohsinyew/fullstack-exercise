using Enrollment.Api.Models;

namespace Enrollment.Api.Data;

/// <summary>Fixed data inserted by the migration: statuses, majors, courses and which courses count toward each major.</summary>
public static class ReferenceData
{
    private static readonly (string Code, string Name)[] MajorDefinitions =
    [
        ("BIO", "Biology"),
        ("BUS", "Business Administration"),
        ("CHEM", "Chemistry"),
        ("CE", "Civil Engineering"),
        ("CS", "Computer Science"),
        ("ECON", "Economics"),
        ("ENG", "English Literature"),
        ("HIST", "History"),
        ("MATH", "Mathematics"),
        ("PHYS", "Physics"),
        ("POLS", "Political Science"),
        ("PSYC", "Psychology")
    ];

    /// <summary>Each course with the majors it counts toward.</summary>
    private static readonly (string Code, string Title, string[] MajorCodes)[] CourseDefinitions =
    [
        ("BIO101", "Cell Biology", ["BIO"]),
        ("BIO210", "Genetics", ["BIO"]),
        ("BIO305", "Ecology and Evolution", ["BIO"]),
        ("CHEM101", "General Chemistry", ["CHEM", "BIO", "CE"]),
        ("CHEM220", "Organic Chemistry", ["CHEM", "BIO"]),
        ("CHEM310", "Physical Chemistry", ["CHEM", "PHYS"]),
        ("BUS101", "Principles of Management", ["BUS"]),
        ("BUS210", "Financial Accounting", ["BUS", "ECON"]),
        ("BUS320", "Marketing Strategy", ["BUS"]),
        ("ECON101", "Microeconomics", ["ECON", "BUS"]),
        ("ECON102", "Macroeconomics", ["ECON", "BUS", "POLS"]),
        ("ECON310", "Econometrics", ["ECON"]),
        ("CS101", "Introduction to Programming", ["CS", "MATH", "PHYS"]),
        ("CS201", "Data Structures", ["CS"]),
        ("CS301", "Introduction to Algorithms", ["CS", "MATH"]),
        ("CS340", "Database Systems", ["CS"]),
        ("CS410", "Operating Systems", ["CS"]),
        ("MATH101", "Calculus I", ["MATH", "CS", "PHYS", "CE", "ECON"]),
        ("MATH201", "Linear Algebra", ["MATH", "CS", "PHYS", "CE"]),
        ("MATH310", "Probability and Statistics", ["MATH", "CS", "ECON", "PSYC"]),
        ("MATH420", "Real Analysis", ["MATH"]),
        ("PHYS101", "Mechanics", ["PHYS", "CE"]),
        ("PHYS210", "Electromagnetism", ["PHYS", "CE"]),
        ("PHYS330", "Quantum Mechanics", ["PHYS"]),
        ("CE101", "Engineering Statics", ["CE"]),
        ("CE250", "Structural Engineering", ["CE"]),
        ("CE330", "Fluid Mechanics", ["CE"]),
        ("HIST101", "World History", ["HIST", "POLS"]),
        ("HIST220", "Modern European History", ["HIST"]),
        ("HIST310", "History of the United States", ["HIST", "POLS"]),
        ("POLS101", "Introduction to Political Science", ["POLS"]),
        ("POLS230", "Constitutional Law", ["POLS", "HIST"]),
        ("POLS340", "International Relations", ["POLS"]),
        ("ENG101", "Introduction to Literature", ["ENG"]),
        ("ENG220", "Shakespeare", ["ENG"]),
        ("ENG315", "Creative Writing", ["ENG"]),
        ("PSYC101", "Introduction to Psychology", ["PSYC"]),
        ("PSYC230", "Cognitive Psychology", ["PSYC"]),
        ("PSYC320", "Developmental Psychology", ["PSYC"])
    ];

    public static IReadOnlyList<Status> Statuses { get; } = CreateStatuses();

    public static IReadOnlyList<Major> Majors { get; } = CreateMajors();

    public static IReadOnlyList<Course> Courses { get; } = CreateCourses();

    public static IReadOnlyList<MajorCourse> MajorCourses { get; } = CreateMajorCourses();

    public static IReadOnlyDictionary<int, int[]> CourseIdsByMajorId { get; } = CreateCourseIdsByMajorId();

    private static List<Status> CreateStatuses()
    {
        var statuses = new List<Status>();

        foreach (var status in Enum.GetValues<EnrollmentStatus>())
        {
            statuses.Add(new Status { Id = status, Name = status.ToString() });
        }

        return statuses;
    }

    // Ids are list positions starting at 1, so keep the order stable.
    private static List<Major> CreateMajors()
    {
        var majors = new List<Major>();

        for (var index = 0; index < MajorDefinitions.Length; index++)
        {
            var definition = MajorDefinitions[index];
            majors.Add(new Major { Id = index + 1, Code = definition.Code, Name = definition.Name });
        }

        return majors;
    }

    private static List<Course> CreateCourses()
    {
        var courses = new List<Course>();

        for (var index = 0; index < CourseDefinitions.Length; index++)
        {
            var definition = CourseDefinitions[index];
            courses.Add(new Course { Id = index + 1, Code = definition.Code, Title = definition.Title });
        }

        return courses;
    }

    private static Dictionary<int, int[]> CreateCourseIdsByMajorId()
    {
        var courseIdsByMajorId = new Dictionary<int, List<int>>();

        foreach (var majorCourse in MajorCourses)
        {
            if (!courseIdsByMajorId.ContainsKey(majorCourse.MajorId))
            {
                courseIdsByMajorId[majorCourse.MajorId] = new List<int>();
            }

            courseIdsByMajorId[majorCourse.MajorId].Add(majorCourse.CourseId);
        }

        var result = new Dictionary<int, int[]>();

        foreach (var entry in courseIdsByMajorId)
        {
            result[entry.Key] = entry.Value.ToArray();
        }

        return result;
    }

    private static List<MajorCourse> CreateMajorCourses()
    {
        var majorCourses = new List<MajorCourse>();

        for (var index = 0; index < CourseDefinitions.Length; index++)
        {
            var courseId = index + 1;

            foreach (var majorCode in CourseDefinitions[index].MajorCodes)
            {
                majorCourses.Add(new MajorCourse { MajorId = MajorIdByCode(majorCode), CourseId = courseId });
            }
        }

        return majorCourses;
    }

    public static int MajorIdByCode(string code)
    {
        foreach (var major in Majors)
        {
            if (major.Code == code)
            {
                return major.Id;
            }
        }

        throw new ArgumentException($"There is no major with code '{code}'.", nameof(code));
    }

    public static int CourseIdByCode(string code)
    {
        foreach (var course in Courses)
        {
            if (course.Code == code)
            {
                return course.Id;
            }
        }

        throw new ArgumentException($"There is no course with code '{code}'.", nameof(code));
    }
}
