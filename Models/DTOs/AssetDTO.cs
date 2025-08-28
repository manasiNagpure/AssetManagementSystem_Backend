using System;

namespace AssetManagementSystem.Models.DTOs
{
    public class AssetDTO
    {
        public int AssetId { get; set; }
        public string AssetNo { get; set; } = string.Empty;
        public string AssetName { get; set; } = string.Empty;
        public int AssetCategoryId { get; set; }
        public string? AssetModel { get; set; }
        public DateTime? ManufacturingDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public decimal AssetValue { get; set; }
        public string AssetStatus { get; set; } = "Available";
    }
}
