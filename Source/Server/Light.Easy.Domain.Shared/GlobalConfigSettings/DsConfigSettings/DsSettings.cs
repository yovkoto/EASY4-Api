namespace Light.Easy.Domain.Shared.GlobalConfigSettings.DsConfigSettings
{
    public class DsSettings
    {
        public string ExternalSignerUrl_ { get; set; }

        public string ExternalSignerUrl__ { get; set; }

        public string ExternalSignerUrl8 { get; set; }

        public string ExternalSignerUrl { get; set; }

        public string ArchiveUrl____ { get; set; }

        public string ArchiveUrl___ { get; set; }

        public string ArchiveUrl { get; set; }

        public string ArchiveUrl_ { get; set; }

        public string AuthAttribute { get; set; }

        public string BridgeUrl_ { get; set; }

        public string BridgeUrl { get; set; }

        public string AuthAttribute_ { get; set; }

        public string OnFinalUrl { get; set; }

        public StampingsSettings Stampings { get; set; }
    }

    public class StampingsSettings
    {
        public OffsetTag Otelo { get; set; }

        public OffsetTag OteloConsent { get; set; }

        public OffsetTag Dsl { get; set; }

        public OffsetTag DslBookService { get; set; }

        public OffsetTag DslConsent { get; set; }

        public OffsetTag Vf { get; set; }

        public OffsetTag VfConsent { get; set; }

        public OffsetTag VfBusinessConsent { get; set; }

        public OffsetTag Cable1 { get; set; }

        public OffsetTag Cable2 { get; set; }

        public OffsetTag CableConsent { get; set; }

        public OffsetTag CableTv { get; set; }

        public OffsetTag CableTvConsent { get; set; }

        public OffsetTag CableSepa { get; set; }

        public OffsetTag TivanoPorting1 { get; set; }

        public OffsetTag TivanoPorting2 { get; set; }

        public OffsetTag TivanoActivation1 { get; set; }

        public OffsetTag TivanoActivation2 { get; set; }

        public OffsetTag TivanoConsent { get; set; }

        public string VfCustomerTag { get; set; }

        public string VfConsentTag { get; set; }
    }

    public class OffsetTag
    {
        public int OffsetPosX { get; set; }

        public int OffsetPosY { get; set; }

        public string Tag { get; set; }
    }
}
