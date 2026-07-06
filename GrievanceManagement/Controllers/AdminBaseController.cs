using Microsoft.AspNetCore.Mvc;

namespace ITManagement.Controllers
{
    public class AdminBaseController : Controller
    {
        protected IActionResult CheckAdminAccess()
        {
            if (HttpContext.Session.GetString("IsITAdmin") != "true")
                return RedirectToAction("Index", "Dashboard");

            return null;
        }
    }
}
