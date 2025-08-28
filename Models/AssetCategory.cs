using System.Collections.Generic;

namespace AssetManagementSystem.Models
{
    public class AssetCategory
    {
        public int AssetCategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public ICollection<Asset>? Assets { get; set; }
    }
}
