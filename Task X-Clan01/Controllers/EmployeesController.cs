using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Task_X_Clan01.Data;
using Task_X_Clan01.Models;
using Task_X_Clan01.Models.Entities;

namespace Task_X_Clan01.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public EmployeesController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult GetAllEmployees()
        {
            return Ok(dbContext.Employees.ToList()); 
        }

        [HttpGet]
        [Route("{id:guid}")]
        public IActionResult GetEmployeesById(Guid id) 
        {
            var Employee = dbContext.Employees.Find(id);
            if (Employee is null) 
            {
                return NotFound();  
            }

            return Ok(Employee);
        }

        [HttpPost]
        public IActionResult AddEmployee(AddEmployeeDto addEmployeeDto )
        {
            var employeeEntity = new Employee()
            {
                Name = addEmployeeDto.Name,
                Email=addEmployeeDto.Email,
                Phone = addEmployeeDto.Phone,
                Salary= addEmployeeDto.Salary,

            };

            dbContext.Employees.Add(employeeEntity);
            dbContext.SaveChanges();

            return Ok(employeeEntity);
        }

        [HttpPut]
        [Route("{id:guid}")]

        public IActionResult UpdateEmployee(Guid id,UpdateEmployeeDto updateEmployeeDto)
        {
            var Employee=dbContext.Employees.Find(id);
            if(Employee is null)
            {
                return NotFound();
            }
            Employee.Name = updateEmployeeDto.Name;
            Employee.Email = updateEmployeeDto.Email;
            Employee.Phone = updateEmployeeDto.Phone;
            Employee.Salary = updateEmployeeDto.Salary;

            dbContext.SaveChanges();    
            return Ok(Employee);
        }

        [HttpDelete]
        [Route("{id:guid}")]

        public IActionResult DeleteEmployee(Guid id) 
        {
            var employee=dbContext.Employees.Find(id);
            if(employee is null)
            {
                return NotFound();    
            }
            dbContext.Employees.Remove(employee);
            dbContext.SaveChanges();
            return Ok();    
        
        }
    }
}
