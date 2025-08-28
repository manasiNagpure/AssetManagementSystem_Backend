using AssetManagementSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AssetManagementSystem.Interfaces
{
    public interface IAssetAllocationService
    {
        Task<AssetAllocation> AllocateAsset(AssetAllocation allocation);
        Task<AssetAllocation> UpdateAllocation(int id, AssetAllocation allocation);
        Task<AssetAllocation> DeleteAllocation(int id);
        Task<IEnumerable<AssetAllocation>> GetAllAllocations();
        Task<AssetAllocation> GetAllocationById(int id);
    }
}
