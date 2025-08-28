using System;

namespace AssetManagementSystem.Exceptions
{
    public class NoEntriesException : Exception
    {
        public NoEntriesException(string message = "No records found.") : base(message) { }
    }
}
