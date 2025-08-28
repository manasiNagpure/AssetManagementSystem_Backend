using AssetManagementSystem.Exceptions;
using AssetManagementSystem.Interfaces;
using AssetManagementSystem.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AssetManagementSystem.Services
{
    public class ServiceRequestService : IServiceRequestService
    {
        private readonly IRepository<int, ServiceRequest> _repo;

        public ServiceRequestService(IRepository<int, ServiceRequest> repo)
        {
            _repo = repo;
        }

        public async Task<ServiceRequest> AddRequest(ServiceRequest request)
        {
            var all = await _repo.GetAll();
            if (all.Any(r => r.AssetAllocationId == request.AssetAllocationId && r.Status == "Open"))
                throw new DuplicateRequestException("An open service request for this allocation already exists.");

            request.Status = "Open";
            return await _repo.Add(request);
        }

        public async Task<ServiceRequest> UpdateRequest(int id, ServiceRequest request)
        {
            return await _repo.Update(id, request);
        }


        public async Task<ServiceRequest> DeleteRequest(int id)
        {
            var existing = await _repo.GetById(id);
            if (existing == null)
                throw new NotFoundException();

            return await _repo.Delete(id);
        }

        public async Task<IEnumerable<ServiceRequest>> GetRequests(int pageNumber, int pageSize)
        {
            var requests = await _repo.GetPaged(pageNumber, pageSize);
            if (!requests.Any())
                throw new NoEntriesException();

            return requests;
        }

        public async Task<ServiceRequest> GetRequestById(int id)
        {
            var request = await _repo.GetById(id);
            if (request == null)
                throw new NotFoundException();

            return request;
        }
    }
}
