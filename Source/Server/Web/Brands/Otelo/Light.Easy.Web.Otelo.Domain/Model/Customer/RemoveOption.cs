using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Model.Customer
{
    public class RemoveOption
    {
        [JsonProperty("tariffoption_id")]
        public string OptionId { get; set; }

        [JsonProperty("void")]
        public string VoId { get; set; }
    }
}
