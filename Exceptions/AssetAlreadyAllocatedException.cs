using System;

namespace AssetManagementSystem.Exceptions
{
    public class AssetAlreadyAllocatedException : Exception
    {
        public AssetAlreadyAllocatedException(string message = "This asset is already allocated to someone.")
            : base(message) { }
    }
}
