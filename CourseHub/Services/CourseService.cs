using CourseHub.Data;
using CourseHub.Models;
using CourseHub.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace CourseHub.Services;

public class CourseService : ICourseService
{
    private readonly ApplicationDbContext _context;
    public CourseService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task EnrollStudentAsync(string studentId, int courseId)
    {
        var entry = new Enrollment
        {
            StudentId = studentId,
            CourseId = courseId
        };
        await _context.Enrollments.AddAsync(entry);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Course>> GetAllCoursesAsync(bool includeEnrollments = false)
    {

        return includeEnrollments ? await _context.Courses.Include(c => c.Enrollments).ToListAsync()
                                  : await _context.Courses.ToListAsync();
    }

    public async Task<Course?> GetCourseByIdAsync(int id)
    {
        return await _context.Courses.FindAsync(id);
    }

    public async Task<List<Course>> GetCoursesByStudentAsync(string studentId)
    {
        return await _context.Enrollments.
            Where(e => e.StudentId == studentId)
            .Include(e => e.Course)
            .Select(e => e.Course)
            .ToListAsync();
    }
}
