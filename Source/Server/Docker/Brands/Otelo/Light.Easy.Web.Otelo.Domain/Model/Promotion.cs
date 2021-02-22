using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Model
{
    public class Promotion
    {
        [JsonProperty("promotion_id")]
        public int promotionId { get; set; }

        public string name { get; set; }
    }
}
