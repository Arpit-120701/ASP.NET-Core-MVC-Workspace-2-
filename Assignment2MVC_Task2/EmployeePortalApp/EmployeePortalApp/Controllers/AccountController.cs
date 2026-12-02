using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace EmployeePortalApp.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        // Caches output for 60 seconds
        [AllowAnonymous]
        [OutputCache(Duration = 60)]
        public IActionResult Index()
        {
            ViewBag.GeneratedAt = DateTime.Now.ToString("HH:mm:ss");
            return View();
        }

        // Accessible only to authenticated users (via controller-level [Authorize])
        public IActionResult EmployeeDetails()
        {
            decimal salary = 80000m;
            decimal bonus = CalculateBonus(salary, 0.15m);

            ViewBag.EmployeeName = User.Identity?.Name ?? "Authenticated Employee";
            ViewBag.Salary = salary;
            ViewBag.Bonus = bonus;

            return View();
        }

        // Allows unauthenticated users to reach the login action
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        // Public helper method excluded from MVC routing
        [NonAction]
        public decimal CalculateBonus(decimal salary, decimal rate)
        {
            return salary * rate;
        }
    }
}