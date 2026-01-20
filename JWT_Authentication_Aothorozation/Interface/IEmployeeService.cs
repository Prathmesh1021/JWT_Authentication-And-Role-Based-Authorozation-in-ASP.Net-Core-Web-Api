using JWT_Authentication_Authorozation.Models;

namespace JWT_Authentication_Authorozation.Interface
{
    public interface IEmployeeService
    {
        public List<Employee> GetEmployeeDetails();
        public Employee AddEmployee(Employee employee);
    }
}
