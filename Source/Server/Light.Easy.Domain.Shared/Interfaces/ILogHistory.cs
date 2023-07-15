namespace Light.Easy.Domain.Shared.Interfaces
{
    using System;

    public interface ILogHistory
    {
    }

    public class HistoryCompareAttribute : Attribute
    {
        public bool Exclude { get; set; }
    }
}
