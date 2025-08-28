using System.Collections.Generic;
using System.Threading.Tasks;

namespace AssetManagementSystem.Interfaces
{
    public interface IRepository<TKey, TEntity>
    {
        Task<TEntity> Add(TEntity entity);
        Task<TEntity> Update(TKey key, TEntity entity);
        Task<TEntity> Delete(TKey key);
        Task<TEntity> GetById(TKey key);
        Task<IEnumerable<TEntity>> GetAll();
        Task<IEnumerable<TEntity>> GetPaged(int pageNumber, int pageSize);
    }
}
