using System;

namespace AssetManagementSystem.Exceptions
{
    public class DuplicateRequestException : Exception
    {
        public DuplicateRequestException(string message = "Duplicate request detected.") : base(message) { }
    }
}
