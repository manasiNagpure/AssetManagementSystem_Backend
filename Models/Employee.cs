using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AssetManagementSystem.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public string? Gender { get; set; }
        public string? ContactNumber { get; set; }
        public string? Address { get; set; }

        [Required]
        public string Role { get; set; } = "Employee"; // Admin or Employee

        public User? User { get; set; }
        public ICollection<AssetAllocation>? AssetAllocations { get; set; }
        public ICollection<AuditRequest>? AuditRequests { get; set; }
    }
}
