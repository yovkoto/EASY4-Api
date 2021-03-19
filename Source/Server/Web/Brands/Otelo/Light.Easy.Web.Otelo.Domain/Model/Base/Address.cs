using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Model.Base
{
    public class Address
    {
        public string houseNumber { get; set; }

        public string street { get; set; }

        [JsonProperty("house_number")]
        public string nr { get; set; }

        public string zip { get; set; }

        public string city { get; set; }

        public string supplement { get; set; }
    }
}
