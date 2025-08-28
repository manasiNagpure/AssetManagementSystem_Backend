using AssetManagementSystem.Exceptions;
using AssetManagementSystem.Interfaces;
using AssetManagementSystem.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AssetManagementSystem.Services
{
    public class AssetAllocationService : IAssetAllocationService
    {
        private readonly IRepository<int, AssetAllocation> _repo;

        public AssetAllocationService(IRepository<int, AssetAllocation> repo)
        {
            _repo = repo;
        }

        public async Task<AssetAllocation> AllocateAsset(AssetAllocation allocation)
        {
            // Use generic GetAll() method to get allocations
            var all = await _repo.GetAll();
            if (all.Any(a => a.AssetId == allocation.AssetId && a.Status == "Active"))
                throw new AssetAlreadyAllocatedException();

            // Use generic Add() method to add allocation
            return await _repo.Add(allocation);
        }

        public async Task<AssetAllocation> UpdateAllocation(int id, AssetAllocation alloc)
        {
            return await _repo.Update(id, alloc);
        }


        public async Task<AssetAllocation> DeleteAllocation(int id)
        {
            var existing = await _repo.GetById(id);
            if (existing == null)
                throw new NotFoundException();

            return await _repo.Delete(id);
        }

        public async Task<IEnumerable<AssetAllocation>> GetAllAllocations()
        {
            // Use generic GetAll() method
            var allocations = await _repo.GetAll();
            if (!allocations.Any())
                throw new NoEntriesException();

            return allocations;
        }

        public async Task<AssetAllocation> GetAllocationById(int id)
        {
            var allocation = await _repo.GetById(id);
            if (allocation == null)
                throw new NotFoundException();

            return allocation;
        }
    }
}
