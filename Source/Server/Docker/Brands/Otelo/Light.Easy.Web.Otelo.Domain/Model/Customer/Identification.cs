using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Model.Customer
{
    public enum EIdCardMedium {
        IDC, EID, PSP, DRL, OTH, TPP, TIC, ERP
    }

    public enum EIdCardType {
        DE_IDENTIFICATION_CARD, EU_IDENTIFICATION_CARD, PASSPORT, DRIVER_LICENSE, OTHER, TEMPORARY_PASSPORT, TEMPORARY_IDENTIFICATION_CARD, ELECTRONIC_RESIDENCE_PERMIT
    }

    public class Identification
    {
        public string number { get; set; }

        public string authority { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public EIdCardMedium medium { get; set; }

        public string nationality { get; set; }

        [JsonProperty("id_card_valid_to")]
        public string validTo { get; set; }

        [JsonProperty("id_card_signature_date")]
        public string validFrom { get; set; }

        [JsonProperty("ident_person")]
        public string identPerson { get; set; }
    }
}
