using System;

namespace Application.Common.Exceptions
{
    public class DeleteUserException : Exception
    {
        public DeleteUserException() : base() { }
        public DeleteUserException(string message) : base(message) { }
        public DeleteUserException(string message, Exception inner) : base(message, inner) { }
    }
}
