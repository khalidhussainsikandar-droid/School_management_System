using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace School_management_System.Areas.Student.Controllers;

[Area("Student")]
[Authorize(Roles = "Student")]
public class AttendanceController : Controller { public IActionResult Index() => View(); }
