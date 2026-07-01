using Microsoft.AspNetCore.Mvc;

namespace HotelManagement.Web.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }

        public IActionResult Rooms()
        {
            return View();
        }

        public IActionResult Bookings()
        {
            return View();
        }

        public IActionResult Customers()
        {
            return View();
        }

        public IActionResult Employees()
        {
            return View();
        }

        public IActionResult Reports()
        {
            return View();
        }

        public IActionResult Services()
        {
            return View();
        }

        public IActionResult Settings()
        {
            return View("Setting");
        }

        public IActionResult DesignPatterns()
        {
            return View();
        }

        public IActionResult Login()
        {
            return Redirect("/User/Login");
        }
    }
}