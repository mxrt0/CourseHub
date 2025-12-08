using CourseHub.Models;

namespace CourseHub.Services.Contracts;

public interface ICourseService
{
    Task<List<Course>> GetAllCoursesAsync(bool includeEnrollments = false);
    Task<Course?> GetCourseByIdAsync(int id);
    Task EnrollStudentAsync(string studentId, int courseId);
    Task<List<Course>> GetCoursesByStudentAsync(string studentId);
    Task AddCourseAsync(string name, string description, string instructorId);
}
