using AssetManagementSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AssetManagementSystem.Interfaces
{
    public interface IAssetService
    {
        Task<Asset> AddAsset(Asset asset);
        Task<Asset> UpdateAsset(int id, Asset asset);
        Task<Asset> DeleteAsset(int id);
        Task<IEnumerable<Asset>> GetAssets(int pageNumber, int pageSize);
        Task<Asset> GetAssetById(int id);
        Task<Asset> GetAssetByName(string assetName); // NEW
    }
}
