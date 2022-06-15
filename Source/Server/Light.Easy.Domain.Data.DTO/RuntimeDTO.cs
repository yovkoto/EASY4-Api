namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Common.Enums;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class RuntimeDTO
    {
        public int Value { get; set; }

        public EPeriodType Type { get; set; }

        public int Unit { get; set; }
    }
}
