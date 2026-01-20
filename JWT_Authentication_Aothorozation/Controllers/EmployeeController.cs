using JWT_Authentication_Authorozation.Interface;
using JWT_Authentication_Authorozation.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JWT_Authentication_Authorozation.Controllers
{
    public class EmployeeController : Controller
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
