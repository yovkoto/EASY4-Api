using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Model.Base
{
    public class Sim
    {
        [JsonProperty("icc_id")]
        public string id { get; set; }
    }
}
