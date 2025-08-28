using AssetManagementSystem.Contexts;
using AssetManagementSystem.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AssetManagementSystem.Repositories
{
    public abstract class RepositoryDB<TKey, T> : IRepository<TKey, T> where T : class
    {
        protected readonly AssetManagementContext _context;

        protected RepositoryDB(AssetManagementContext context)
        {
            _context = context;
        }

        public virtual async Task<T> Add(T entity)
        {
            _context.Set<T>().Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public virtual async Task<T> Delete(TKey key)
        {
            var entity = await GetById(key);
            if (entity == null) return null;
            _context.Set<T>().Remove(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public abstract Task<T> GetById(TKey key);
        public abstract Task<IEnumerable<T>> GetAll();

        public virtual async Task<IEnumerable<T>> GetPaged(int pageNumber, int pageSize)
        {
            return await _context.Set<T>()
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public virtual async Task<T> Update(TKey key, T entity)
        {
            var existing = await GetById(key);
            if (existing == null) return null;
            _context.Entry(existing).CurrentValues.SetValues(entity);
            await _context.SaveChangesAsync();
            return entity;
        }
    }
}
