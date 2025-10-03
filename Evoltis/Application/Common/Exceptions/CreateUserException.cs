using System;

namespace Application.Common.Exceptions
{
    public class CreateUserException : Exception
    {
        public CreateUserException() : base() { }
        public CreateUserException(string message) : base(message) { }
        public CreateUserException(string message, Exception inner) : base(message, inner) { }
    }
}
