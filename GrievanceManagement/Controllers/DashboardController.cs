using Microsoft.AspNetCore.Mvc;

namespace ITManagement.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
