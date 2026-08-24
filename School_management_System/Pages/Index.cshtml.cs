using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace School_management_System.Pages
{
    public class IndexModel : PageModel
    {
        public IActionResult OnGet()
        {
            // Redirect root URL to MVC landing page (use explicit path to avoid redirect loop)
            return Redirect("/Home/Index");
        }
    }
}
