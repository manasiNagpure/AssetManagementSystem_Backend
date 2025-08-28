using AssetManagementSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AssetManagementSystem.Interfaces
{
    public interface IAuditRequestService
    {
        Task<AuditRequest> CreateAuditRequest(AuditRequest request);
        Task<IEnumerable<AuditRequest>> GetAuditRequests(int pageNumber, int pageSize);
        Task<AuditRequest> GetAuditRequestById(int id);
    }
}
