using EmployeeApi.Data;
using EmployeeApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
namespace EmployeeApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController :ControllerBase
    {
        private readonly AppDbContext _context;

        public EmployeeController(AppDbContext context  )
        {
            _context = context;
        }

        //fetch all employees
        [HttpGet]
        public IActionResult GetAllEmployees()
        {
            var employees=_context.Employees.ToList();
            return Ok(employees);
        }

        //fetch employee by id
        [HttpGet("{id}")]
        public IActionResult GetEmployeeById(int id)
        {
            var employee = _context.Employees.Find(id);

            if (employee == null)
                return NotFound();
            return Ok(employee);
        }

        //add new employee
        [HttpPost]
        public IActionResult Create(Employees employee)
        {
            _context.Employees.Add(employee);
            _context.SaveChanges();
            return Ok(employee);
        }

        //update employee
        [HttpPut("{id}")]
        public IActionResult Update(int id,Employees employee)
        {
            var emp = _context.Employees.Find(id);
            if (emp == null)
            {
                return NotFound();
            }

            emp.Name= employee.Name;
            emp.Salary= employee.Salary;
            emp.JoiningDate= employee.JoiningDate;
            _context.SaveChanges();
            return Ok(employee);
        }

        //delete employee
        [HttpDelete("{id}")]
        public  IActionResult Delete(int id)
        { 
            var emp = _context.Employees.Find(id);
            if (emp == null)
                return NotFound();

            _context.Employees.Remove(emp);
            _context.SaveChanges();
            return Ok("Employee deleted");
        }

        //filter by salary
        [HttpGet("salary/{minSalary}")]
        public IActionResult FilterSalary(decimal minSalary)
        {
            var emp=_context.Employees
                .Where(e=>e.Salary>=minSalary)
                .ToList();

            return Ok(emp);
        }





    }
}
