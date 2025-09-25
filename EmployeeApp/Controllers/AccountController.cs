using Microsoft.AspNetCore.Mvc;
using EmployeeApp.Models;

namespace EmployeeApp.Controllers
{
    public class AccountController : Controller
    {   
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(Login login)
        {
            if (login.Username == "Peter" && login.Password == "pass@123")
            {
                return RedirectToAction("Index", "Employees");
            }
            ViewBag.Message = "Sai tên đăng nhập hoặc mật khẩu!";
            return View();
        }
    }
}
