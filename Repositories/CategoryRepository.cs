using AssetManagementSystem.Contexts;
using AssetManagementSystem.Interfaces;
using AssetManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AssetManagementSystem.Repositories
{
    public class CategoryRepository : IRepository<int, AssetCategory>
    {
        private readonly AssetManagementContext _context;

        public CategoryRepository(AssetManagementContext context)
        {
            _context = context;
        }

        public async Task<AssetCategory> Add(AssetCategory entity)
        {
            _context.AssetCategories.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<AssetCategory> Delete(int key)
        {
            var existing = await _context.AssetCategories.FindAsync(key);
            if (existing == null) return null;
            _context.AssetCategories.Remove(existing);
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<IEnumerable<AssetCategory>> GetAll()
        {
            return await _context.AssetCategories.ToListAsync();
        }

        public async Task<AssetCategory> GetById(int key)
        {
            return await _context.AssetCategories.FindAsync(key);
        }

        public async Task<IEnumerable<AssetCategory>> GetPaged(int pageNumber, int pageSize)
        {
            return await _context.AssetCategories
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<AssetCategory> Update(int key, AssetCategory entity)
        {
            var existing = await _context.AssetCategories.FindAsync(key);
            if (existing == null)
                throw new Exception("Category not found.");

            existing.CategoryName = entity.CategoryName;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<AssetCategory> GetByName(string name)
        {
            return await _context.AssetCategories
                .FirstOrDefaultAsync(c => c.CategoryName == name);
        }


    }
}
