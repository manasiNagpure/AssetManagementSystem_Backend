using AssetManagementSystem.Exceptions;
using AssetManagementSystem.Interfaces;
using AssetManagementSystem.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AssetManagementSystem.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IRepository<int, Employee> _repo;

        public EmployeeService(IRepository<int, Employee> repo)
        {
            _repo = repo;
        }

        public async Task<Employee> AddEmployee(Employee employee)
        {
            // You can add duplicate checks for email/username if needed
            return await _repo.Add(employee);
        }

        public async Task<Employee> UpdateEmployee(int id, Employee employee)
        {
            return await _repo.Update(id, employee);
        }


        public async Task<Employee> DeleteEmployee(int id)
        {
            var existing = await _repo.GetById(id);
            if (existing == null)
                throw new NotFoundException();

            return await _repo.Delete(id);
        }

        public async Task<IEnumerable<Employee>> GetEmployees(int pageNumber, int pageSize)
        {
            var employees = await _repo.GetPaged(pageNumber, pageSize);
            if (!employees.Any())
                throw new NoEntriesException();

            return employees;
        }

        public async Task<Employee> GetEmployeeById(int id)
        {
            var employee = await _repo.GetById(id);
            if (employee == null)
                throw new NotFoundException();

            return employee;
        }
    }
}
