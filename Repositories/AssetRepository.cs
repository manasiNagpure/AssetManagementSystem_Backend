using AssetManagementSystem.Contexts;
using AssetManagementSystem.Exceptions;
using AssetManagementSystem.Interfaces;
using AssetManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AssetManagementSystem.Repositories
{
    public class AssetRepository : IRepository<int, Asset>
    {
        private readonly AssetManagementContext _context;

        public AssetRepository(AssetManagementContext context)
        {
            _context = context;
        }

        public async Task<Asset> Add(Asset entity)
        {
            _context.Assets.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<Asset> Delete(int key)
        {
            var entity = await _context.Assets.FindAsync(key);
            if (entity == null) return null;
            _context.Assets.Remove(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<IEnumerable<Asset>> GetAll()
        {
            return await _context.Assets.ToListAsync();
        }

        public async Task<Asset> GetById(int key)
        {
            return await _context.Assets.FindAsync(key);
        }

        public async Task<IEnumerable<Asset>> GetPaged(int pageNumber, int pageSize)
        {
            return await _context.Assets
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<Asset> Update(int key, Asset entity)
        {
            var existing = await _context.Assets.FindAsync(key);
            if (existing == null)
                throw new NotFoundException();

            // Update fields...
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<Asset> GetByName(string assetName)
        {
            return await _context.Assets
                .FirstOrDefaultAsync(a => a.AssetName == assetName);
        }


    }
}
