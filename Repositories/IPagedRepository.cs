using System.Collections.Generic;
using System.Threading.Tasks;

namespace AssetManagementSystem.Interfaces
{
    public interface IPagedRepository<TKey, TEntity> where TEntity : class
    {
        Task<IEnumerable<TEntity>> GetPaged(int pageNumber, int pageSize);
    }
}
