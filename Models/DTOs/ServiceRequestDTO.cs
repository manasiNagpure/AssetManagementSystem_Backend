using System;

namespace AssetManagementSystem.Models.DTOs
{
    public class ServiceRequestDTO
    {
        public int ServiceRequestId { get; set; }
        public int AssetAllocationId { get; set; }
        public string Description { get; set; } = string.Empty;
        public int IssueTypeId { get; set; }
        public DateTime RequestDate { get; set; }
        public string Status { get; set; } = "Open";
    }
}
