using CourseHub.Models;

namespace CourseHub.Services.Contracts;

public interface ICourseService
{
    Task<List<Course>> GetAllCoursesAsync();
    Task<Course?> GetCourseByIdAsync(int id);
    Task EnrollStudentAsync(string studentId, int courseId);
    Task<List<Course>> GetCoursesByStudentAsync(string studentId);
}
