using System;

namespace AssetManagementSystem.Models.DTOs
{
    public class AssetAllocationDTO
    {
        public int AssetAllocationId { get; set; }
        public int AssetId { get; set; }
        public int EmployeeId { get; set; }
        public DateTime AllocatedDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        // Active, Returned, Damaged
        public string Status { get; set; } = "Active";
    }
}
