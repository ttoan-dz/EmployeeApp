using Microsoft.AspNetCore.Mvc;
using EmployeeApp.Models;
using System.Collections.Generic;

namespace EmployeeApp.Controllers
{
    public class EmployeesController : Controller
    {
        private static List<Employee> _employees = new List<Employee>
        {
            new Employee { Id = 1, FullName = "Nguyen Van A", Gender = "Male", Phone = "0123456789", Email = "a@email.com", Salary = 5000, Status = true },
            new Employee { Id = 2, FullName = "Tran Thi B", Gender = "Female", Phone = "0987654321", Email = "b@email.com", Salary = 6000, Status = false }
        };

        public IActionResult Index()
        {
            return View(_employees);
        }
    }
}
