namespace Light.Easy.Osf.Domain.Exceptions
{
    using System;

    public class OsfException : Exception
    {
        public OsfException(string message)
            : base(message)
        {

        }
    }
}
