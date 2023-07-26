namespace Light.Easy.Tools.App.Base
{
    using System;

    public class EasyTaskException : Exception
    {
        public EasyTaskException(string message)
            : base(message)
        {
        }
    }
}
