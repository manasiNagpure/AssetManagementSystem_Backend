using AssetManagementSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AssetManagementSystem.Interfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<AssetCategory>> GetCategories(int pageNumber, int pageSize);
        Task<AssetCategory> AddCategory(AssetCategory category);
        Task<AssetCategory> UpdateCategory(int id, AssetCategory category);
        Task<AssetCategory> DeleteCategory(int id);
        Task<AssetCategory> GetCategoryById(int id); // NEW
        Task<AssetCategory> GetCategoryByName(string name); // NEW
    }
}
