using EmployeeAdminPortal1.Data;
using EmployeeAdminPortal1.Models.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace EmployeeAdminPortal1.Controllers
{
    //localhost:xxx/api/employees

    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        //click on dbContext and press cntrl plus . and select assign private field
        private readonly ApplicationDbContext dbContext;

        //create a constructor 
        public EmployeesController(ApplicationDbContext dbContext) 
        {
            this.dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult GetAllEmployees()
        {
            //var allEmployess = dbContext.Employees.ToList();

            // return Ok(allEmployess);

            // one line code option

            return Ok(dbContext.Employees.ToList());

        }
        [HttpPost]
        public IActionResult AddEmployee(Models.AddEmployeeDto addEmployeeDto)
        {
            var employeeEntity = new Employees()
            {
                Name = addEmployeeDto.Name,
                Email = addEmployeeDto.Email,
                Phone = addEmployeeDto.Phone,
                Salary = addEmployeeDto.Salary
            };

            dbContext.Employees.Add(employeeEntity);
            dbContext.SaveChanges();

            return Ok(employeeEntity);



        }


    }
}
