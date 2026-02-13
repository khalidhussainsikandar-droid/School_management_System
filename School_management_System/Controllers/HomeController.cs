using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace School_management_System.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            if (User.IsInRole("Admin"))
                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
            if (User.IsInRole("Teacher"))
                return RedirectToAction("Index", "Dashboard", new { area = "Teacher" });
            if (User.IsInRole("Student"))
                return RedirectToAction("Index", "Dashboard", new { area = "Student" });
            if (User.IsInRole("Parent"))
                return RedirectToAction("Index", "Dashboard", new { area = "Parent" });
        }
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View();
    }
}
