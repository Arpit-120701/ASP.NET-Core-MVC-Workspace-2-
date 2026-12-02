using Microsoft.AspNetCore.Mvc;

namespace EmployeeInfoApp.Controllers
{
    public class EmployeeController : Controller
    {
        // Accessible via /Employee/Profile instead of /Employee/GetEmployeeProfile
        [ActionName("Profile")]
        public IActionResult GetEmployeeProfile()
        {
            string formattedSummary = FormatEmployeeSummary(101, "Ananya Rao", 75000m);
            ViewBag.Summary = formattedSummary;
            return View("Profile");
        }

        // Public helper method excluded from MVC routing
        [NonAction]
        public string FormatEmployeeSummary(int eno, string ename, decimal esal)
        {
            return $"Employee #{eno}: {ename} (Salary: {esal:N2})";
        }

        // Responds only to GET and POST requests at /Employee/Status
        [AcceptVerbs("GET", "POST")]
        public IActionResult Status()
        {
            ViewBag.MethodUsed = HttpContext.Request.Method;
            return View();
        }
    }
}