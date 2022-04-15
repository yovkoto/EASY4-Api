namespace Light.Easy.Domain.Data
{
    using Light.Easy.Domain.Data.Base;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Text.Json.Serialization;

    public class OptionRule
    {
        public int OptionId { get; set; }
        public virtual Option Option { get; set; }
        public int TypeId { get; set; }
        public string RemoveSOC { get; set; }
    }
}
