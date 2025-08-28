using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AssetManagementSystem.Models
{
    public class Asset
    {
        public int AssetId { get; set; }

        [Required]
        public string AssetNo { get; set; } = string.Empty;

        [Required]
        public string AssetName { get; set; } = string.Empty;

        public int AssetCategoryId { get; set; }
        public AssetCategory? AssetCategory { get; set; }

        public string? AssetModel { get; set; }
        public DateTime? ManufacturingDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public decimal AssetValue { get; set; }

        // Available, Allocated, InService, Retired
        public string AssetStatus { get; set; } = "Available";

        public ICollection<AssetAllocation>? AssetAllocations { get; set; }
        public ICollection<AuditRequest>? AuditRequests { get; set; }
    }
}
