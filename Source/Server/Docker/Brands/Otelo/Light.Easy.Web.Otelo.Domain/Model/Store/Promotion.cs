using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Model.Store
{
    public class Promotion
    {
        [JsonProperty("promotion_id")]
        public int id { get; set; }
    }
}
