using Microsoft.AspNetCore.Mvc;

namespace Employee_Leave_and_Overtime_Management_System.Controllers
{
    public class DepartmentsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
