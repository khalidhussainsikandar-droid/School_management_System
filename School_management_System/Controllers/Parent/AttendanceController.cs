using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace School_management_System.Areas.Parent.Controllers;

[Area("Parent")]
[Authorize(Roles = "Parent")]
public class AttendanceController : Controller { public IActionResult Index() => View(); }
