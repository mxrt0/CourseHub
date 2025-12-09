using CourseHub.Models;
using CourseHub.Services.Contracts;
using CourseHub.Utils;
using CourseHub.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseHub.Controllers
{
    public class CoursesController : Controller
    {
        private readonly ICourseService _courseService;
        private readonly IUserService _userService;
        public CoursesController(ICourseService courseService, IUserService userService)
        {
            _courseService = courseService;
            _userService = userService;
        }
        // TODO: Make smarter arrangement for instructors in the latest courses tab
        public async Task<IActionResult> AllCourses(string search, string instructorName, bool onlyEnrolled)
        {
            IEnumerable<Course> courses = await _courseService.GetAllCoursesAsync(includeEnrollments: true);

            if (!string.IsNullOrWhiteSpace(search))
            {
                courses = courses.Where(c => c.Description.Contains(search, StringComparison.OrdinalIgnoreCase)
                                            || c.Title.Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrEmpty(instructorName))
            {
                courses = courses.Where(c => c.Instructor is not null && c.Instructor.DisplayName == instructorName);
            }

            var instructors = await _userService.GetUsersInRoleAsync("Instructor");

            var model = new AllCoursesViewModel
            {
                Courses = onlyEnrolled ? courses.Where(c => c.Enrollments.Any(e => e.StudentId == _userService.GetUserIdByClaimsPrincipal(User))).ToList()
                                        : courses.ToList(),
                Instructors = instructors.ToList(),
                SearchQuery = search,
                SelectedInstructorId = (await _userService.GetUsersInRoleAsync("Instructor"))?
                                        .FirstOrDefault(u => u.DisplayName == instructorName)?
                                        .Id ?? "N/A",
            };
            return View(model);
        }

        [HttpGet]
        [Authorize(Roles = "Instructor")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Instructor")]

        public async Task<IActionResult> Create(CreateCourseViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var instructorId = _userService.GetUserIdByClaimsPrincipal(User);

            await _courseService.AddCourseAsync(model.Title, model.Description, instructorId!);

            TempData["SuccessMessage"] = Messages.SuccessfullyCreatedCourseMessage;
            return RedirectToAction("Index", "Home");
        }

        [Authorize]

        public async Task<IActionResult> Enroll(int id)
        {
            try
            {
                var course = await _courseService.GetCourseByIdAsync(id);
                string? userId = _userService.GetUserIdByClaimsPrincipal(User);
                if (userId is null)
                {
                    return RedirectToPage("/Account/Login", new { area = "Identity", returnUrl = $"/Courses/Enroll/{id}" });
                }
                else if (course is null)
                {
                    return NotFound();
                }
                else if (course.InstructorId == userId)
                {
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    await _courseService.EnrollStudentAsync(userId, course.Id);
                }
                return RedirectToAction(nameof(Enrolled), new { id = course.Id });
            }
            catch (Exception ex)
            {
                var vm = new ErrorViewModel
                {
                    Title = "Enrollment Failed",
                    Message = ex.Message
                };
                return View("~/Views/Shared/Error.cshtml", vm);
            }
        }

        public async Task<IActionResult> Enrolled(int id)
        {
            var course = await _courseService.GetCourseByIdAsync(id);
            if (course is null)
            {
                return NotFound();
            }
            return View(course);
        }

    }
}
