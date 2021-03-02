using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Model.Booking
{
    public class Topup
    {
        [JsonProperty("single_topup_amount")]
        public int singleTopupAmount { get; set; }

        [JsonProperty("auto_topup")]
        public AutoTopup autoTopup { get; set; }
    }
}
