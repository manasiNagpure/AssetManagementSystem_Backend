using AssetManagementSystem.Contexts;
using AssetManagementSystem.Interfaces;
using AssetManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AssetManagementSystem.Repositories
{
    public class AssetAllocationRepository : IRepository<int, AssetAllocation>
    {
        private readonly AssetManagementContext _context;

        public AssetAllocationRepository(AssetManagementContext context)
        {
            _context = context;
        }

        public async Task<AssetAllocation> Add(AssetAllocation entity)
        {
            _context.AssetAllocations.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<IEnumerable<AssetAllocation>> GetAll()
        {
            return await _context.AssetAllocations.ToListAsync();
        }

        public async Task<IEnumerable<AssetAllocation>> GetPaged(int pageNumber, int pageSize)
        {
            return await _context.AssetAllocations
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<AssetAllocation> GetById(int key)
        {
            return await _context.AssetAllocations.FindAsync(key);
        }

        public async Task<AssetAllocation> Update(int key, AssetAllocation entity)
        {
            var existing = await _context.AssetAllocations.FindAsync(key);
            if (existing == null)
                throw new Exception("Allocation not found.");

            existing.AssetId = entity.AssetId;
            existing.EmployeeId = entity.EmployeeId;
            existing.AllocatedDate = entity.AllocatedDate;
            existing.ReturnDate = entity.ReturnDate;
            existing.Status = entity.Status;

            await _context.SaveChangesAsync();
            return existing;
        }


        public async Task<AssetAllocation> Delete(int key)
        {
            var existing = await _context.AssetAllocations.FindAsync(key);
            if (existing == null)
                return null;

            _context.AssetAllocations.Remove(existing);
            await _context.SaveChangesAsync();
            return existing;
        }
    }
}
