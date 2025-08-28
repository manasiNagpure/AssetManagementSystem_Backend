using AssetManagementSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AssetManagementSystem.Interfaces
{
    public interface IEmployeeService
    {
        Task<Employee> AddEmployee(Employee employee);
        Task<Employee> UpdateEmployee(int id, Employee employee);
        Task<Employee> DeleteEmployee(int id);
        Task<IEnumerable<Employee>> GetEmployees(int pageNumber, int pageSize);
        Task<Employee> GetEmployeeById(int id);
    }
}
