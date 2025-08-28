using AssetManagementSystem.Contexts;
using AssetManagementSystem.Interfaces;
using AssetManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AssetManagementSystem.Repositories
{
    public class EmployeeRepository : IRepository<int, Employee>
    {
        private readonly AssetManagementContext _context;
        public EmployeeRepository(AssetManagementContext context)
        {
            _context = context;
        }

        public async Task<Employee> Add(Employee entity)
        {
            _context.Employees.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<IEnumerable<Employee>> GetAll()
        {
            return await _context.Employees.ToListAsync();
        }

        public async Task<IEnumerable<Employee>> GetPaged(int pageNumber, int pageSize)
        {
            return await _context.Employees
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<Employee> GetById(int key)
        {
            return await _context.Employees.FindAsync(key);
        }

        public async Task<Employee> Update(int key, Employee entity)
        {
            var existing = await _context.Employees.FindAsync(key);
            if (existing == null)
                throw new Exception("Employee not found.");

            existing.Name = entity.Name;
            existing.Gender = entity.Gender;
            existing.ContactNumber = entity.ContactNumber;
            existing.Address = entity.Address;
            existing.Role = entity.Role;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<Employee> Delete(int key)
        {
            var existing = await _context.Employees.FindAsync(key);
            if (existing == null) return null;
            _context.Employees.Remove(existing);
            await _context.SaveChangesAsync();
            return existing;
        }
    }
}
