using ASP.NETCoreD03.Data.Context;
using ASP.NETCoreD03.Models;
using ASP.NETCoreD03.ViewModels.Employee;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ASP.NETCoreD03.Controllers
{
    public class EmployeeController : Controller
    {
        /*------------------------------------------------------------------*/
        AppDbContext db = new AppDbContext();
        /*------------------------------------------------------------------*/
        [HttpGet]
        public IActionResult IndexV01()
        {
            //var employees = db.Employees.ToList();
            var employees = db.Employees.Include(e => e.Department).ToList();
            return View(employees);
        }
        /*------------------------------------------------------------------*/
        [HttpGet]
        public IActionResult IndexV02()
        {
            //var employees = db.Employees.ToList();
            var employees = db.Employees.Include(e => e.Department).ToList();

            // Mapping From Domain Model To View Model
            // We Can Use AutoMapper Library To Do This Mapping
            // Custom Mapping
            var employeesVM = employees.Select(e => new EmployeeReadVM
            {
                Id = e.Id,
                Name = e.Name,
                Age = e.Age,
                Salary = e.Salary,
                Department = e.Department.Name
            }).ToList();

            return View(employeesVM);
        }
        /*------------------------------------------------------------------*/
        public IActionResult Details(int id)
        {
            var employee = db.Employees.Include(e => e.Department).FirstOrDefault(e => e.Id == id);
            if (employee == null)
            {
                return NotFound();
            }

            var employeeVM = new EmployeeReadVM
            {
                Id = employee.Id,
                Name = employee.Name,
                Age = employee.Age,
                Salary = employee.Salary,
                Department = employee.Department.Name
            };
            return View(employeeVM);
        }
        /*------------------------------------------------------------------*/
        [HttpGet]
        public IActionResult CreateV01()
        {
            ViewBag.Departments = new SelectList(db.Departments, "Id", "Name");
            return View();
        }
        /*------------------------------------------------------------------*/
        [HttpPost]
        public IActionResult CreateV01(Employee employee)
        {
            // Get Department Id
            // Get Department From Database
            // Department == null ? Return Error : Get Department Id
            db.Employees.Add(employee);
            db.SaveChanges();
            return RedirectToAction(nameof(IndexV01));
        }
        /*------------------------------------------------------------------*/
        [HttpGet]
        public IActionResult CreateV02()
        {
            var selectListItems = db.Departments.Select(d => new SelectListItem
            {
                Value = d.Id.ToString(),
                Text = d.Name
            }).ToList();
            var employeeCreateVM = new EmployeeCreateVM
            {
                Departments = selectListItems
            };
            return View(employeeCreateVM);
        }
        /*------------------------------------------------------------------*/
        [HttpPost]
        public IActionResult CreateV02(EmployeeCreateVM employeeCreateVM)
        {
            // Map From View Model To Domain Model
            var employee = new Employee
            {
                // Id Will Be Generated Automatically By Database
                Name = employeeCreateVM.Name,
                Age = employeeCreateVM.Age,
                Salary = employeeCreateVM.Salary,
                DepartmentId = employeeCreateVM.DepartmentId
            };
            db.Employees.Add(employee);
            db.SaveChanges();
            return RedirectToAction(nameof(IndexV02));
        }
        /*------------------------------------------------------------------*/
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var employee = db.Employees.Include(e => e.Department).FirstOrDefault(e => e.Id == id);
            if (employee == null)
            {
                return NotFound();
            }
            var employeeEditVM = new EmployeeEditVM
            {
                Id = employee.Id,
                Name = employee.Name,
                Age = employee.Age,
                Salary = employee.Salary,
                DepartmentId = employee.DepartmentId,
                DepartmentName = employee.Department.Name,
                Departments = db.Departments.Select(d => new SelectListItem
                {
                    Value = d.Id.ToString(),
                    Text = d.Name
                }).ToList()
            };

            return View(employeeEditVM);
        }
        /*------------------------------------------------------------------*/
        [HttpPost]
        public IActionResult Edit(EmployeeEditVM employeeEditVM)
        {
            var employee = db.Employees.FirstOrDefault(e => e.Id == employeeEditVM.Id);
            if (employee == null)
            {
                return NotFound();
            }

            //// Map From View Model To Domain Model
            //var employeeToUpdate = new Employee
            //{
            //    Id = employeeEditVM.Id,
            //    Name = employeeEditVM.Name,
            //    //Age = employeeEditVM.Age,
            //    //Salary = employeeEditVM.Salary,
            //    DepartmentId = employeeEditVM.DepartmentId
            //};
            //db.Employees.Update(employeeToUpdate);

            employee.Name = employeeEditVM.Name;
            employee.Age = employeeEditVM.Age;
            employee.Salary = employeeEditVM.Salary;
            employee.DepartmentId = employeeEditVM.DepartmentId;
            db.SaveChanges();
            return RedirectToAction(nameof(IndexV02));
        }
        /*------------------------------------------------------------------*/
        public  IActionResult Delete(int id)
        {
            var employee = db.Employees.FirstOrDefault(e => e.Id == id);
            if (employee == null)
            {
                return NotFound();
            }
            db.Remove(employee);
            //db.Employees.Remove(employee);
            db.SaveChanges();
            return RedirectToAction(nameof(IndexV02));
        }
        /*------------------------------------------------------------------*/
    }
}
