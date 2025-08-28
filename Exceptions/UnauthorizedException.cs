using System;

namespace AssetManagementSystem.Exceptions
{
    public class UnauthorizedException : Exception
    {
        public UnauthorizedException(string message = "You are not authorized for this action.") : base(message) { }
    }
}
