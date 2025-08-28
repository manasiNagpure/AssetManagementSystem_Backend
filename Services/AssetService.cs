using AssetManagementSystem.Exceptions;
using AssetManagementSystem.Interfaces;
using AssetManagementSystem.Models;
using AssetManagementSystem.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AssetManagementSystem.Services
{
    public class AssetService : IAssetService
    {
        private readonly IRepository<int, Asset> _repo;

        public AssetService(IRepository<int, Asset> repo)
        {
            _repo = repo;
        }

        public async Task<Asset> AddAsset(Asset asset)
        {
            var all = await _repo.GetAll();
            if (all.Any(a => a.AssetNo == asset.AssetNo))
                throw new DuplicateRequestException("Asset number already exists.");

            asset.AssetStatus = "Available";
            return await _repo.Add(asset);
        }

        public async Task<Asset> UpdateAsset(int id, Asset asset)
        {
            return await _repo.Update(id, asset);
        }


        public async Task<Asset> DeleteAsset(int id)
        {
            var existing = await _repo.GetById(id);
            if (existing == null)
                throw new NotFoundException();
            return await _repo.Delete(id);
        }

        public async Task<IEnumerable<Asset>> GetAssets(int pageNumber, int pageSize)
        {
            var assets = await _repo.GetPaged(pageNumber, pageSize);
            if (!assets.Any())
                throw new NoEntriesException();
            return assets;
        }

        public async Task<Asset> GetAssetById(int id)
        {
            var asset = await _repo.GetById(id);
            if (asset == null)
                throw new NotFoundException();
            return asset;
        }

        public async Task<Asset> GetAssetByName(string assetName)
        {
            var assetRepo = _repo as AssetRepository;
            var asset = await assetRepo.GetByName(assetName);
            if (asset == null) throw new NotFoundException();
            return asset;
        }

    }
}
