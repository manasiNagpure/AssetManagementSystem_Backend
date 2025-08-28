using System;

namespace AssetManagementSystem.Models
{
    public class AuditRequest
    {
        public int AuditRequestId { get; set; }
        public int AssetId { get; set; }
        public Asset? Asset { get; set; }

        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }

        public DateTime AuditDate { get; set; } = DateTime.UtcNow;

        // Pending, Completed, Failed
        public string Status { get; set; } = "Pending";
    }
}
