namespace Light.Easy.Domain.Shared.GlobalConfigSettings.OsfConfigSettings
{
    using System.Collections.Generic;

    public class OsfSettings
    {
        public string SCCassification { get; set; }

        public string ContainerName { get; set; }

        public LigSettings Lig { get; set; }

        public ServicePinSettings ServicePin { get; set; }

        public SessionSettings SessionSandbox { get; set; }

        public SessionSettings SessionPre { get; set; }

        public SessionSettings Session { get; set; }

        public LeadSettings LeadSandbox { get; set; }

        public LeadSettings Lead { get; set; }

        public CusAnonymizedSettings CUSAnonymized { get; set; }

        public CustomerSearchSettings CustomerSearch { get; set; }

        public CustomerSearchSettings InstalledBase { get; set; }

        public PcatExportSettings PcatExport { get; set; }

        public GetNbaSettings GetNBA { get; set; }

        public ProcessFeedbackSettings ProcessFeedback { get; set; }

        public string NBAsocs { get; set; }
    }

    public class LigSettings
    {
        public string LigUrlInt { get; set; }

        public string LigUrl { get; set; }

        public string CallbackUrl { get; set; }

        public CertificateSettings Certificate { get; set; }
    }

    public class CertificateSettings
    {
        public bool UseCert { get; set; }

        public string CertName { get; set; }

        public string CertPass { get; set; }
    }

    public class ServicePinSettings
    {
        public string Url { get; set; }

        public string UrlX { get; set; }

        public string Data { get; set; }

        public Dictionary<string, string> Headers { get; set; }
    }

    public class SessionSettings
    {
        public string Url { get; set; }

        public Dictionary<string, string> Headers { get; set; }

        public string Data { get; set; }
    }

    public class LeadSettings
    {
        public string Url { get; set; }

        public Dictionary<string, string> Headers { get; set; }
    }

    public class CusAnonymizedSettings
    {
        public string Url { get; set; }

        public string UrlMock { get; set; }

        public Dictionary<string, string> Headers { get; set; }
    }

    public class CustomerSearchSettings
    {
        public string Url_h { get; set; }

        public string Url { get; set; }

        public string Url_m { get; set; }

        public Dictionary<string, string> Headers { get; set; }
    }

    public class PcatExportSettings
    {
        public string Url { get; set; }

        public Dictionary<string, string> Headers { get; set; }
    }

    public class GetNbaSettings
    {
        public string UrlINT { get; set; }

        public string Url { get; set; }

        public string UrlMock { get; set; }

        public Dictionary<string, string> Headers { get; set; }
    }

    public class ProcessFeedbackSettings
    {
        public string Url { get; set; }

        public Dictionary<string, string> Headers { get; set; }
    }

}
