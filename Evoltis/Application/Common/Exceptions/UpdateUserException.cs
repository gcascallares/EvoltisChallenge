using System;

namespace Application.Common.Exceptions
{
    public class UpdateUserException : Exception
    {
        public UpdateUserException() : base() { }
        public UpdateUserException(string message) : base(message) { }
        public UpdateUserException(string message, Exception inner) : base(message, inner) { }
    }
}
