using CourseHub.Data;
using CourseHub.Models;
using CourseHub.Services.Contracts;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CourseHub.Services;

public class CourseService : ICourseService
{
    private readonly ApplicationDbContext _context;
    private readonly IDbLogger _logger;
    private readonly UserManager<ApplicationUser> _userManager;
    public CourseService(ApplicationDbContext context, IDbLogger logger,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _logger = logger;
        _userManager = userManager;
    }

    public async Task AddCourseAsync(string name, string description, string instructorId)
    {
        try
        {
            var entry = new Course
            {
                Title = name,
                Description = description,
                CreatedAt = DateTime.UtcNow,
                InstructorId = instructorId
            };
            _context.Courses.Add(entry);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            await _logger.LogAsync(ex.Message, LogLevel.Error);
            throw;
        }
    }

    public async Task EnrollStudentAsync(string studentId, int courseId)
    {
        try
        {
            var entry = new Enrollment
            {
                StudentId = studentId,
                CourseId = courseId
            };
            await _context.Enrollments.AddAsync(entry);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            await _logger.LogAsync(ex.Message, LogLevel.Error);
            throw;
        }
    }

    public async Task<List<Course>> GetAllCoursesAsync(bool includeEnrollments = false)
    {
        try
        {
            return includeEnrollments ? await _context.Courses
                .Include(c => c.Enrollments)
                .ThenInclude(e => e.Student)
                .Include(c => c.Instructor)
                .ToListAsync()
                                  : await _context.Courses.Include(c => c.Instructor).ToListAsync();
        }
        catch (Exception ex)
        {
            await _logger.LogAsync(ex.Message, LogLevel.Error);
            throw;
        }
    }

    public async Task<Course?> GetCourseByIdAsync(int id)
    {
        return await _context.Courses.FindAsync(id);
    }

    public async Task<List<Course>> GetCoursesByStudentAsync(string studentId)
    {
        try
        {
            return await _context.Enrollments.
            Where(e => e.StudentId == studentId)
            .Include(e => e.Course)
            .Select(e => e.Course)
            .ToListAsync();
        }
        catch (Exception ex)
        {
            await _logger.LogAsync(ex.Message, LogLevel.Error);
            throw;
        }
    }


}
