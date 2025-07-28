namespace Light.Easy.Scim.Domain.Exceptions
{
    using System;

    public class DuplicateException : Exception
    {
        public DuplicateException(string message) : base(message)
        {
        }
    }
}