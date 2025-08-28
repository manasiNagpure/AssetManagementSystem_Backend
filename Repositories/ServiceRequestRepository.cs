using AssetManagementSystem.Contexts;
using AssetManagementSystem.Interfaces;
using AssetManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AssetManagementSystem.Repositories
{
    public class ServiceRequestRepository : IRepository<int, ServiceRequest>
    {
        private readonly AssetManagementContext _context;

        public ServiceRequestRepository(AssetManagementContext context)
        {
            _context = context;
        }

        public async Task<ServiceRequest> Add(ServiceRequest entity)
        {
            _context.ServiceRequests.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<ServiceRequest> Delete(int key)
        {
            var existing = await _context.ServiceRequests.FindAsync(key);
            if (existing == null) return null;
            _context.ServiceRequests.Remove(existing);
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<IEnumerable<ServiceRequest>> GetAll()
        {
            return await _context.ServiceRequests.ToListAsync();
        }

        public async Task<ServiceRequest> GetById(int key)
        {
            return await _context.ServiceRequests.FindAsync(key);
        }

        public async Task<IEnumerable<ServiceRequest>> GetPaged(int pageNumber, int pageSize)
        {
            return await _context.ServiceRequests
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<ServiceRequest> Update(int key, ServiceRequest entity)
        {
            var existing = await _context.ServiceRequests.FindAsync(key);
            if (existing == null)
                throw new Exception("Request not found.");

            existing.AssetAllocationId = entity.AssetAllocationId;
            existing.Description = entity.Description;
            existing.IssueTypeId = entity.IssueTypeId;
            existing.RequestDate = entity.RequestDate;
            existing.Status = entity.Status;

            await _context.SaveChangesAsync();
            return existing;
        }

    }
}
