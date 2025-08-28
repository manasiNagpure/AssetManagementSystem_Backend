using System;

namespace AssetManagementSystem.Models.DTOs
{
    public class AuditRequestDTO
    {
        public int AuditRequestId { get; set; }
        public int AssetId { get; set; }
        public int EmployeeId { get; set; }
        public DateTime AuditDate { get; set; }
        public string Status { get; set; } = "Pending";
    }
}
