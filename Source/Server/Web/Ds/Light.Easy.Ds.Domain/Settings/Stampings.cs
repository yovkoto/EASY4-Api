namespace Light.Easy.Ds.Domain.Settings
{
    using MongoDB.Bson.Serialization.Attributes;

    [BsonIgnoreExtraElements]
    public class Stampings
    {
        public DsStamping Otelo { get; set; }

        public DsStamping OteloConsent { get; set; }

        public DsStamping Dsl { get; set; }

        public DsStamping DslBookService { get; set; }

        public DsStamping DslConsent { get; set; }

        public DsStamping Vf { get; set; }

        public DsStamping VfConsent { get; set; }

        public DsStamping VfBusinessConsent { get; set; }

        public DsStamping Cable1 { get; set; }

        public DsStamping Cable2 { get; set; }

        public DsStamping CableConsent { get; set; }

        public DsStamping CableTv { get; set; }

        public DsStamping CableTvConsent { get; set; }

        public DsStamping CableSepa { get; set; }

        public DsStamping TivanoDsl2Porting1 { get; set; }

        public DsStamping TivanoDsl2Porting2 { get; set; }

        public DsStamping TivanoDsl2Activation1 { get; set; }

        public DsStamping TivanoDsl2Activation2 { get; set; }

        public DsStamping TivanoConsent { get; set; }

        public DsStamping Dsl2Consent { get; set; }

        public string VfCustomerTag { get; set; }

        public string VfConsentTag { get; set; }
    }
}
