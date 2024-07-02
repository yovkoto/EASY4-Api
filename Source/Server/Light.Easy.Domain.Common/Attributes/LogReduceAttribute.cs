namespace Light.Easy.Domain.Common.Attributes
{
    using System;

        [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
        public class LogReduceAttribute : Attribute
        {
            public bool LogLength { get; set; }
        }
}
