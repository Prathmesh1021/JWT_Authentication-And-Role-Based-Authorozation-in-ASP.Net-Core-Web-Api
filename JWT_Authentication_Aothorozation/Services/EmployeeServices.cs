using JWT_Authentication_Authorozation.Context;
using JWT_Authentication_Authorozation.Interface;
using JWT_Authentication_Authorozation.Models;

namespace JWT_Authentication_Authorozation.Services
{
    public class EmployeeServices : IEmployeeService
    {
        private readonly JwtContext _context;    
        public EmployeeServices(JwtContext context)
        {
          _context = context;         
        }
        public Employee AddEmployee(Employee employee)
        {
            var Emp = _context.Employees.Add(employee);
            _context.SaveChanges();
            return Emp.Entity;
        }

        public List<Employee> GetEmployeeDetails()
        {
            var Employee = _context.Employees.ToList();
            return Employee;    
        }
    }
}
