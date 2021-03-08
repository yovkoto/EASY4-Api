using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Model.Customer
{
    public enum EToupupAutoType
    {
        TWICE_PER_MONTH, ONCE_PER_MONTH, EVERY_TWO_MONTHS, DAY_OF_MONTH, ACCOUNT_BALANCE
    }

    public class ToupAuto
    {
        public int amount { get; set; }

        public int trigger { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public EToupupAutoType type { get; set; }
    }
}
