using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IdentityCourseApp.Controllers
{
    [Authorize] // Protect the whole controller (only authenticated users)
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
