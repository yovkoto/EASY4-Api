namespace Light.Easy.Web.Otelo.Domain.Model.Customer
{
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;

    public enum EIdCardMedium
    {
        IDC,
        EID,
        PSP,
        DRL,
        OTH,
        TPP,
        TIC,
        ERP
    }

    public enum EIdCardType
    {
        DE_IDENTIFICATION_CARD,
        EU_IDENTIFICATION_CARD,
        PASSPORT,
        DRIVER_LICENSE,
        OTHER,
        TEMPORARY_PASSPORT,
        TEMPORARY_IDENTIFICATION_CARD,
        ELECTRONIC_RESIDENCE_PERMIT
    }

    public enum EIdMethodType
    {
        store,
        video
    }

    public class Identification
    {
        public string Number { get; set; }

        public string Authority { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public EIdCardMedium Medium { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public EIdMethodType? Method { get; set; }

        public string Nationality { get; set; }

        [JsonProperty("id_card_valid_to")]
        public string ValidTo { get; set; }

        [JsonProperty("id_card_signature_date")]
        public string ValidFrom { get; set; }

        [JsonProperty("ident_person")]
        public string IdentPerson { get; set; }
    }
}
