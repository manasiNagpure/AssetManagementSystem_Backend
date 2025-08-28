using System;
using System.Collections.Generic;

namespace AssetManagementSystem.Models
{
    public class AssetAllocation
    {
        public int AssetAllocationId { get; set; }

        public int AssetId { get; set; }
        public Asset? Asset { get; set; }

        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }

        public DateTime AllocatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? ReturnDate { get; set; }

        // Active, Returned, Damaged — Must be set explicitly by service
        public string Status { get; set; }

        public ICollection<ServiceRequest>? ServiceRequests { get; set; }
    }
}
