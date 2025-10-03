using System;

namespace Application.Common.Exceptions
{
    public class GetUserException : Exception
    {
        public GetUserException() : base() { }
        public GetUserException(string message) : base(message) { }
        public GetUserException(string message, Exception inner) : base(message, inner) { }
    }
}
