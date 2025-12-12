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

        public async Task<IActionResult> AllCourses(string search, string instructorName, bool onlyEnrolled, string sort, bool myCreated = false, bool myEnrolled = false)
        {
            IEnumerable<Course> courses = await _courseService.GetAllCoursesAsync(includeEnrollments: true);
            string? userId = _userService.GetUserIdByClaimsPrincipal(User);
            var instructors = await _userService.GetUsersInRoleAsync("Instructor");
            if (!myCreated && !myEnrolled)
            {
                if (await _userService.IsInRoleAsync(userId, "Instructor"))
                {
                    courses = courses.Where(c => c.InstructorId != userId);
                    instructors = instructors.Where(i => i.Id != userId);
                }
            }
            if (!string.IsNullOrWhiteSpace(search))
            {
                courses = courses.Where(c => c.Description.Contains(search, StringComparison.OrdinalIgnoreCase)
                                            || c.Title.Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrEmpty(sort))
            {
                courses = sort switch
                {
                    "newest" => courses.OrderByDescending(c => c.CreatedAt).ToList(),
                    "oldest" => courses.OrderBy(c => c.CreatedAt).ToList(),
                    _ => courses
                };
            }

            if (myCreated && userId is not null)
            {
                courses = courses.Where(c => c.InstructorId == userId);
            }

            if (myEnrolled && userId is not null)
            {
                var enrolled = await _courseService.GetCoursesByStudentAsync(userId);
                courses = courses.Intersect(enrolled);
            }
            if (!string.IsNullOrWhiteSpace(instructorName) && !myCreated)
            {
                courses = courses.Where(c => c.Instructor is not null && c.Instructor.DisplayName == instructorName);
            }



            var model = new AllCoursesViewModel
            {
                Courses = onlyEnrolled ? courses.Where(c => c.Enrollments.Any(e => e.StudentId == _userService.GetUserIdByClaimsPrincipal(User))).ToList()
                                        : courses.ToList(),
                Instructors = instructors.ToList(),
                SearchQuery = search,
                SelectedInstructorId = (await _userService.GetUsersInRoleAsync("Instructor"))?
                                        .FirstOrDefault(u => u.DisplayName == instructorName)?
                                        .Id ?? "N/A",
                ShowOnlyMyCreated = myCreated,
                ShowOnlyMyEnrolled = myEnrolled,
                Sort = sort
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
        [HttpGet]
        public async Task<IActionResult> Enroll(int id)
        {
            var course = await _courseService.GetCourseByIdAsync(id);
            if (course == null)
                return NotFound();

            string? userId = _userService.GetUserIdByClaimsPrincipal(User);
            if (userId is null)
            {
                return RedirectToPage("/Identity/Account/Login",
                        new { returnUrl = Url.Action("Enroll", "Courses", new { id }) });
            }

            return View("RequestEnroll", course);
        }

        [HttpPost]
        public async Task<IActionResult> EnrollConfirmed(int id)
        {
            try
            {
                var course = await _courseService.GetCourseByIdAsync(id);
                string? userId = _userService.GetUserIdByClaimsPrincipal(User)!;
                if (userId is null)
                {
                    string returnUrl = Url.Action("Enroll", "Courses", new { id })!;
                    return RedirectToPage("/Identity/Account/Login", new { returnUrl });
                }
                if (course is null)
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
