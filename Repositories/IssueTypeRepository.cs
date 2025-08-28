using AssetManagementSystem.Contexts;
using AssetManagementSystem.Interfaces;
using AssetManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace AssetManagementSystem.Repositories
{
    public class IssueTypeRepository : IRepository<int, IssueType>
    {
        private readonly AssetManagementContext _context;
        public IssueTypeRepository(AssetManagementContext context)
        {
            _context = context;
        }

        public async Task<IssueType> Add(IssueType entity)
        {
            _context.IssueTypes.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<IssueType> Delete(int key)
        {
            var issue = await GetById(key);
            if (issue != null)
            {
                _context.IssueTypes.Remove(issue);
                await _context.SaveChangesAsync();
            }
            return issue;
        }

        public async Task<IEnumerable<IssueType>> GetAll()
        {
            return await _context.IssueTypes.ToListAsync();
        }

        public async Task<IEnumerable<IssueType>> GetPaged(int pageNumber, int pageSize)
        {
            return await _context.IssueTypes
                .Skip((pageNumber - 1) * pageSize).Take(pageSize)
                .ToListAsync();
        }

        public async Task<IssueType> GetById(int key)
        {
            return await _context.IssueTypes.FirstOrDefaultAsync(i => i.IssueTypeId == key);
        }

        public async Task<IssueType> Update(int key, IssueType entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return entity;
        }
    }
}
