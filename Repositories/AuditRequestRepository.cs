using AssetManagementSystem.Contexts;
using AssetManagementSystem.Interfaces;
using AssetManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace AssetManagementSystem.Repositories
{
    public class AuditRequestRepository : IRepository<int, AuditRequest>
    {
        private readonly AssetManagementContext _context;
        public AuditRequestRepository(AssetManagementContext context)
        {
            _context = context;
        }

        public async Task<AuditRequest> Add(AuditRequest entity)
        {
            _context.AuditRequests.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<AuditRequest> Delete(int key)
        {
            var aud = await GetById(key);
            if (aud != null)
            {
                _context.AuditRequests.Remove(aud);
                await _context.SaveChangesAsync();
            }
            return aud;
        }

        public async Task<IEnumerable<AuditRequest>> GetAll()
        {
            return await _context.AuditRequests.Include(a => a.Asset).Include(a => a.Employee).ToListAsync();
        }

        public async Task<IEnumerable<AuditRequest>> GetPaged(int pageNumber, int pageSize)
        {
            return await _context.AuditRequests.Include(a => a.Asset).Include(a => a.Employee)
                .Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
        }

        public async Task<AuditRequest> GetById(int key)
        {
            return await _context.AuditRequests.Include(a => a.Asset).Include(a => a.Employee)
                .FirstOrDefaultAsync(a => a.AuditRequestId == key);
        }

        public async Task<AuditRequest> Update(int key, AuditRequest entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return entity;
        }
    }
}
