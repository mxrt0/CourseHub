using CourseHub.Services.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace CourseHub.Controllers;

public class AccountController : Controller
{
    private readonly IUserService _userService;
    public AccountController(IUserService userService)
    {
        _userService = userService;
    }
    public IActionResult Index()
    {
        return View();
    }
}
