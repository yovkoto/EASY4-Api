namespace Light.Easy.Web.Otelo.Domain.Model.Retailer
{
    using Newtonsoft.Json;

    public class Identification : Customer.Identification
    {
        [JsonProperty("id_card_valid_to")]
        public string IdCardValidTo { get; set; }

        [JsonProperty("id_card_signature_date")]
        public string IdCardSignatureDate { get; set; }

        [JsonProperty("ident_person")]
        public new string IdentPerson { get; set; }
    }
}
