namespace Light.Easy.Domain.Shared.Interfaces
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public interface ILogHistory
    {
    }

    public class HistoryCompareAttribute : Attribute
    {
        public bool Exclude { get; set; }
    }
}
