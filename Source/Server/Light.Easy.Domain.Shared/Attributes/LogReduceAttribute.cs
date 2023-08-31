namespace Light.Easy.Domain.Shared.Attributes
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class LogReduceAttribute : Attribute
    {
        public bool LogLenght { get; set; }
    }
}
