using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Model.Retailer
{
    public class Identification : Customer.Identification
    {
        [JsonProperty("id_card_valid_to")]
        public string idCardValidTo { get; set; }

        [JsonProperty("id_card_signature_date")]
        public string idCardSignatureDate { get; set; }

        [JsonProperty("ident_person")]
        public new string identPerson { get; set; }
    }
}
