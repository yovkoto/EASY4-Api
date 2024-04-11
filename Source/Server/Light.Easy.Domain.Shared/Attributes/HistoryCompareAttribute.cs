namespace Light.Easy.Domain.Shared.Attributes
{
    using System;

    public class HistoryCompareAttribute : Attribute
    {
        public bool Exclude { get; set; }
    }
}
