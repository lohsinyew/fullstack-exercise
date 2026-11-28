using System.Linq.Expressions;
using Enrollment.Api.Contracts;
using Enrollment.Api.Data;
using Enrollment.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Enrollment.Api.Services;

public class EnrollmentService(EnrollmentDbContext dbContext, TimeProvider timeProvider) : IEnrollmentService
{
    private static readonly Expression<Func<StudentEnrollment, EnrollmentResponse>> ResponseProjection =
        enrollment => new EnrollmentResponse(
            enrollment.Id,
            enrollment.Student.FullName,
            enrollment.Student.Email,
            enrollment.Student.Major.Code,
            enrollment.Student.Major.Name,
            enrollment.Course.Code,
            enrollment.Course.Title,
            enrollment.StatusId,
            enrollment.CreatedDate,
            enrollment.ModifiedDate);

    public async Task<PagedResult<EnrollmentResponse>> SearchAsync(
        EnrollmentSearchQuery query,
        CancellationToken cancellationToken)
    {
        var allEnrollments = dbContext.Enrollments.AsNoTracking();
        var filteredEnrollments = ApplyFilters(allEnrollments, query);
        var matchingEnrollments = ApplySearch(filteredEnrollments, query);

        var totalCount = await matchingEnrollments.CountAsync(cancellationToken);

        var items = await ApplySorting(matchingEnrollments, query)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(ResponseProjection)
            .ToListAsync(cancellationToken);

        return new PagedResult<EnrollmentResponse>(items, totalCount, query.Page, query.PageSize);
    }

    public async Task<EnrollmentResponse?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await dbContext.Enrollments.AsNoTracking()
            .Where(enrollment => enrollment.Id == id)
            .Select(ResponseProjection)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<EnrollmentResult> CreateAsync(EnrollmentRequest request, CancellationToken cancellationToken)
    {
        var lookup = await FindMajorAndCourseAsync(request, cancellationToken);
        if (lookup.Error is not null)
        {
            return EnrollmentResult.Failure(lookup.Error);
        }

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var email = request.Email!.Trim();
        var student = await dbContext.Students.FirstOrDefaultAsync(s => s.Email == email, cancellationToken);

        if (student is null)
        {
            student = new Student
            {
                FullName = request.StudentName!.Trim(),
                Email = email,
                MajorId = lookup.Major!.Id,
                CreatedDate = now,
                ModifiedDate = now
            };
        }
        else
        {
            if (await IsAlreadyEnrolledAsync(student.Id, lookup.Course!.Id, cancellationToken))
            {
                return AlreadyEnrolled(lookup.Course);
            }

            ApplyStudentDetails(student, request, lookup.Major!, now);
        }

        var enrollment = new StudentEnrollment
        {
            Student = student,
            CourseId = lookup.Course!.Id,
            StatusId = request.Status,
            CreatedDate = now,
            ModifiedDate = now
        };

        dbContext.Enrollments.Add(enrollment);
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            // Two simultaneous requests can both pass the check; the unique index stops the second.
            if (!await IsAlreadyEnrolledByEmailAsync(email, lookup.Course.Id, cancellationToken))
            {
                throw;
            }

            return AlreadyEnrolled(lookup.Course);
        }

        return EnrollmentResult.Success((await GetByIdAsync(enrollment.Id, cancellationToken))!);
    }

    public async Task<EnrollmentResult> UpdateAsync(
        int id,
        EnrollmentRequest request,
        CancellationToken cancellationToken)
    {
        var enrollment = await dbContext.Enrollments
            .Include(e => e.Student)
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (enrollment is null)
        {
            var notFound = new EnrollmentError(EnrollmentFailure.NotFound, string.Empty, "The enrollment was not found.");
            return EnrollmentResult.Failure(notFound);
        }

        var lookup = await FindMajorAndCourseAsync(request, cancellationToken);
        if (lookup.Error is not null)
        {
            return EnrollmentResult.Failure(lookup.Error);
        }

        if (!string.Equals(request.Email!.Trim(), enrollment.Student.Email, StringComparison.OrdinalIgnoreCase))
        {
            var emailChanged = new EnrollmentError(
                EnrollmentFailure.Invalid,
                nameof(EnrollmentRequest.Email),
                "A student's email can't be changed from an enrollment.");
            return EnrollmentResult.Failure(emailChanged);
        }

        var isChangingCourse = lookup.Course!.Id != enrollment.CourseId;
        if (isChangingCourse && await IsAlreadyEnrolledAsync(enrollment.StudentId, lookup.Course.Id, cancellationToken))
        {
            return AlreadyEnrolled(lookup.Course);
        }

        var now = timeProvider.GetUtcNow().UtcDateTime;
        ApplyStudentDetails(enrollment.Student, request, lookup.Major!, now);
        enrollment.CourseId = lookup.Course.Id;
        enrollment.StatusId = request.Status;
        enrollment.ModifiedDate = now;

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            if (!await IsAlreadyEnrolledAsync(enrollment.StudentId, lookup.Course.Id, cancellationToken))
            {
                throw;
            }

            return AlreadyEnrolled(lookup.Course);
        }

        return EnrollmentResult.Success((await GetByIdAsync(id, cancellationToken))!);
    }

    /// <summary>Finds the major and course, and checks the course counts toward the major.</summary>
    private async Task<MajorAndCourse> FindMajorAndCourseAsync(
        EnrollmentRequest request,
        CancellationToken cancellationToken)
    {
        var majorCode = request.MajorCode!.Trim().ToUpperInvariant();
        var major = await dbContext.Majors.FirstOrDefaultAsync(m => m.Code == majorCode, cancellationToken);
        if (major is null)
        {
            return MajorAndCourse.Rejected(nameof(EnrollmentRequest.MajorCode), $"Unknown major code '{request.MajorCode}'.");
        }

        var courseCode = request.CourseCode!.Trim().ToUpperInvariant();
        var course = await dbContext.Courses.FirstOrDefaultAsync(c => c.Code == courseCode, cancellationToken);
        if (course is null)
        {
            return MajorAndCourse.Rejected(nameof(EnrollmentRequest.CourseCode), $"Unknown course code '{request.CourseCode}'.");
        }

        var countsTowardMajor = await dbContext.MajorCourses
            .AnyAsync(mc => mc.MajorId == major.Id && mc.CourseId == course.Id, cancellationToken);
        if (!countsTowardMajor)
        {
            return MajorAndCourse.Rejected(
                nameof(EnrollmentRequest.CourseCode),
                $"{course.Code} {course.Title} does not count toward the {major.Name} major.");
        }

        return new MajorAndCourse(major, course, null);
    }

    private async Task<bool> IsAlreadyEnrolledAsync(int studentId, int courseId, CancellationToken cancellationToken)
    {
        return await dbContext.Enrollments
            .AnyAsync(e => e.StudentId == studentId && e.CourseId == courseId, cancellationToken);
    }

    private async Task<bool> IsAlreadyEnrolledByEmailAsync(string email, int courseId, CancellationToken cancellationToken)
    {
        return await dbContext.Enrollments
            .AnyAsync(e => e.Student.Email == email && e.CourseId == courseId, cancellationToken);
    }

    private static EnrollmentResult AlreadyEnrolled(Course course)
    {
        var error = new EnrollmentError(
            EnrollmentFailure.Conflict,
            nameof(EnrollmentRequest.CourseCode),
            $"The student is already enrolled in {course.Code} {course.Title}.");
        return EnrollmentResult.Failure(error);
    }

    private static void ApplyStudentDetails(Student student, EnrollmentRequest request, Major major, DateTime now)
    {
        var fullName = request.StudentName!.Trim();
        if (student.FullName == fullName && student.MajorId == major.Id)
        {
            return;
        }

        student.FullName = fullName;
        student.MajorId = major.Id;
        student.ModifiedDate = now;
    }

    private static IQueryable<StudentEnrollment> ApplyFilters(
        IQueryable<StudentEnrollment> enrollments,
        EnrollmentSearchQuery query)
    {
        if (query.Status != null)
        {
            var status = query.Status.Value;
            enrollments = enrollments.Where(e => e.StatusId == status);
        }

        if (query.MajorCode != null)
        {
            var majorCode = query.MajorCode;
            enrollments = enrollments.Where(e => e.Student.Major.Code == majorCode);
        }

        return enrollments;
    }

    private static IQueryable<StudentEnrollment> ApplySearch(
        IQueryable<StudentEnrollment> enrollments,
        EnrollmentSearchQuery query)
    {
        var term = query.Search;
        if (term is null)
        {
            return enrollments;
        }

        if (query.Mode == SearchMode.ExactMatch)
        {
            return enrollments.Where(e =>
                e.Student.FullName == term
                || e.Student.Email == term
                || e.Course.Code == term
                || e.Course.Title == term);
        }

        return enrollments.Where(e =>
            e.Student.FullName.Contains(term)
            || e.Student.Email.Contains(term)
            || e.Course.Code.Contains(term)
            || e.Course.Title.Contains(term));
    }

    private static IQueryable<StudentEnrollment> ApplySorting(
        IQueryable<StudentEnrollment> enrollments,
        EnrollmentSearchQuery query)
    {
        var isAscending = query.SortDirection == SortDirection.Ascending;

        IOrderedQueryable<StudentEnrollment> ordered;

        if (query.SortBy == EnrollmentSortField.StudentName)
        {
            ordered = OrderBy(enrollments, e => e.Student.FullName, isAscending);
        }
        else if (query.SortBy == EnrollmentSortField.Email)
        {
            ordered = OrderBy(enrollments, e => e.Student.Email, isAscending);
        }
        else if (query.SortBy == EnrollmentSortField.Course)
        {
            ordered = OrderBy(enrollments, e => e.Course.Code, isAscending);
        }
        else if (query.SortBy == EnrollmentSortField.ModifiedDate)
        {
            ordered = OrderBy(enrollments, e => e.ModifiedDate, isAscending);
        }
        else
        {
            ordered = OrderBy(enrollments, e => e.CreatedDate, isAscending);
        }

        return ordered.ThenBy(e => e.Id);
    }

    private static IOrderedQueryable<StudentEnrollment> OrderBy<TKey>(
        IQueryable<StudentEnrollment> enrollments,
        Expression<Func<StudentEnrollment, TKey>> keySelector,
        bool isAscending)
    {
        if (isAscending)
        {
            return enrollments.OrderBy(keySelector);
        }

        return enrollments.OrderByDescending(keySelector);
    }

    private record MajorAndCourse(Major? Major, Course? Course, EnrollmentError? Error)
    {
        public static MajorAndCourse Rejected(string field, string message)
        {
            var error = new EnrollmentError(EnrollmentFailure.Invalid, field, message);
            return new MajorAndCourse(null, null, error);
        }
    }
}
