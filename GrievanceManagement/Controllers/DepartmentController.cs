using ITManagement.Data;
using ITManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace ITManagement.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly AppDbContext _context;

        public DepartmentController(AppDbContext context)
        {
            _context = context;
        }

        // ================================
        // LOGIN
        // ================================
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string loginId, string loginPass)
        {
            try
            {
                var user = _context.DeptLogs
      .FirstOrDefault(d => d.LoginId == "ITAdmin");

                if (user == null)
                {
                    ViewBag.Error = "User not found.";
                    return View();
                }

                bool validPassword =
                    BCrypt.Net.BCrypt.Verify(loginPass, user.LoginPass);

                if (!validPassword)
                {
                    ViewBag.Error = "Invalid Password.";
                    return View();
                }
                HttpContext.Session.SetString("IsITAdmin", "true");
                HttpContext.Session.SetString("DeptName", "IT Admin");

                return RedirectToAction("ITList", "ITInventory");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Department");
        
        }
        [HttpGet]
        public IActionResult ResetPassword()
        {
            if (HttpContext.Session.GetString("IsITAdmin") != "true")
                return RedirectToAction("Login");

            var users = _context.DeptLogs.ToList();

            return View(users);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ResetPassword(
        string loginId,
        string newPassword,
        string confirmPassword)
        {
            if (HttpContext.Session.GetString("IsITAdmin") != "true")
                return RedirectToAction("Login");

            try
            {
                if (newPassword != confirmPassword)
                {
                    TempData["Error"] = "Passwords do not match.";
                    return RedirectToAction("ResetPassword");
                }

                var user = _context.DeptLogs
                    .FirstOrDefault(x => x.LoginId == loginId);

                if (user == null)
                {
                    TempData["Error"] = "User not found.";
                    return RedirectToAction("ResetPassword");
                }

                user.LoginPass =
                    BCrypt.Net.BCrypt.HashPassword(newPassword, 11);

                _context.SaveChanges();

                TempData["Success"] =
                    $"Password updated for {loginId}";

                return RedirectToAction("ResetPassword");
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("ResetPassword");
            }
        }
    }
}
 