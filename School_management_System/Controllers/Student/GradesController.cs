using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace School_management_System.Areas.Student.Controllers;

[Area("Student")]
[Authorize(Roles = "Student")]
public class GradesController : Controller { public IActionResult Index() => View(); }
