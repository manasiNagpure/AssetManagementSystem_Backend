using AssetManagementSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AssetManagementSystem.Interfaces
{
    public interface IServiceRequestService
    {
        Task<ServiceRequest> AddRequest(ServiceRequest request);
        Task<ServiceRequest> UpdateRequest(int id, ServiceRequest request);
        Task<ServiceRequest> DeleteRequest(int id);
        Task<IEnumerable<ServiceRequest>> GetRequests(int pageNumber, int pageSize);
        Task<ServiceRequest> GetRequestById(int id);
    }
}
