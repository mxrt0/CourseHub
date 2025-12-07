using CourseHub.Models;
using CourseHub.Services.Contracts;
using CourseHub.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseHub.Controllers
{
    public class CoursesController : Controller
    {
        private readonly ICourseService _courseService;
        private readonly IUserService _userService;
        private readonly IConfiguration _config;
        public CoursesController(ICourseService courseService, IUserService userService,
            IConfiguration config)
        {
            _courseService = courseService;
            _userService = userService;
            _config = config;
        }

        public async Task<IActionResult> AllCourses(string search, string instructorId)
        {
            IEnumerable<Course> courses = await _courseService.GetAllCoursesAsync(includeEnrollments: true);

            if (!string.IsNullOrWhiteSpace(search))
            {
                courses = courses.Where(c => c.Description.Contains(search, StringComparison.OrdinalIgnoreCase)
                                          || c.Title.Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrEmpty(instructorId))
            {
                courses = courses.Where(c => c.InstructorId == instructorId);
            }

            var instructors = await _userService.GetUsersInRoleAsync("Instructor");

            var model = new AllCoursesViewModel
            {
                Courses = courses.ToList(),
                Instructors = instructors.ToList(),
                SearchQuery = search,
                SelectedInstructorId = instructorId
            };

            return View(model);
        }

        [Authorize]
        public async Task<IActionResult> Enroll(int id)
        {
            var course = await _courseService.GetCourseByIdAsync(id);
            string? userId = _userService.GetUserIdByClaimsPrincipal(User)!;
            if (userId is null)
            {
                return RedirectToPage("/Account/Login", new { area = "Identity", returnUrl = $"/Courses/Enroll/{id}" });
            }
            else
            {
                await _courseService.EnrollStudentAsync(userId, course!.Id);
            }
            return RedirectToAction(nameof(Enrolled), new { id = course.Id });
        }

        public async Task<IActionResult> Enrolled(int id)
        {
            var course = await _courseService.GetCourseByIdAsync(id);
            return View(course);
        }

    }
}
