using JWT_Authentication_Authorozation.Interface;
using JWT_Authentication_Authorozation.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace JWT_Authentication_Authorozation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EmployeeController : ControllerBase
    {
       
        
            private readonly IEmployeeService _employeeService;

            public EmployeeController(IEmployeeService employeeService)
            {
                _employeeService = employeeService;
            }


            [HttpGet]
            

            public List<Employee> GetEmployee()
            {

                return _employeeService.GetEmployeeDetails();
            }

            [HttpPost]
          
            public Employee AddEmployee([FromBody] Employee employee)

            {
                var emp = _employeeService.AddEmployee(employee);
                return emp;
            }
        }
    }

