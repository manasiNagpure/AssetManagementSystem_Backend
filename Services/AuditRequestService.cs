using AssetManagementSystem.Exceptions;
using AssetManagementSystem.Interfaces;
using AssetManagementSystem.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AssetManagementSystem.Services
{
    public class AuditRequestService : IAuditRequestService
    {
        private readonly IRepository<int, AuditRequest> _repo;

        public AuditRequestService(IRepository<int, AuditRequest> repo)
        {
            _repo = repo;
        }

        public async Task<AuditRequest> CreateAuditRequest(AuditRequest request)
        {
            // Prevent multiple pending audits for same asset/employee
            var audits = await _repo.GetAll();
            bool duplicate = audits.Any(a => a.AssetId == request.AssetId
                                          && a.EmployeeId == request.EmployeeId
                                          && a.Status == "Pending");
            if (duplicate)
                throw new DuplicateRequestException("Pending audit already exists for asset/employee.");

            request.Status = "Pending";
            request.AuditDate = System.DateTime.UtcNow;
            return await _repo.Add(request);
        }

        public async Task<IEnumerable<AuditRequest>> GetAuditRequests(int pageNumber, int pageSize)
        {
            var audits = await _repo.GetPaged(pageNumber, pageSize);
            if (!audits.Any())
                throw new NoEntriesException();
            return audits;
        }

        public async Task<AuditRequest> GetAuditRequestById(int id)
        {
            var audit = await _repo.GetById(id);
            if (audit == null)
                throw new NotFoundException();
            return audit;
        }


    }
}
