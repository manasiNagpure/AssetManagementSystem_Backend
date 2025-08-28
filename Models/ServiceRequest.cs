using System;

namespace AssetManagementSystem.Models
{
    public class ServiceRequest
    {
        public int ServiceRequestId { get; set; }

        public int AssetAllocationId { get; set; }
        public AssetAllocation? AssetAllocation { get; set; }

        public string? Description { get; set; }

        public int? IssueTypeId { get; set; }
        public IssueType? IssueType { get; set; }

        public DateTime RequestDate { get; set; } = DateTime.UtcNow;

        // Open, In Progress, Closed
        public string Status { get; set; } = "Open";
    }
}
