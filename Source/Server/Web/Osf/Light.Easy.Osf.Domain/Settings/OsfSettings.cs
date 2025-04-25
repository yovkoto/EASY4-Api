namespace Light.Easy.Osf.Domain.Settings
{
    using Light.Easy.Domain.Common.Models;

    public class OsfSettings
    {
        public LigSettings Lig { get; set; }

        public APIsSettings Session { get; set; }

        public APIsSettings Lead { get; set; }

        public APIsSettings SessionVodafon { get; set; }

        public APIsSettings ServicePin { get; set; }

        public APIsSettings CustomerSearch { get; set; }

        public APIsSettings InstalledBase { get; set; }

        public APIsSettings PcatExport { get; set; }

        public APIsSettings Address { get; set; }

        public APIsSettings CUSAnonymized { get; set; }

        public bool? SkipOsf { get; set; }

        public bool CanSkipOsf
        {
            get { return this.SkipOsf.HasValue ? this.SkipOsf.Value : false; }
        }

        public string SI { get; set; }

        public string SCCassification { get; set; }

        public string StagingCallbackUrl { get; set; }

        public string ContainerName { get; set; }

        public APIsSettings GetNBA { get; set; }

        public APIsSettings ProcessFeedback { get; set; }

        public string NBAsocs { get; set; }

        public override string ToString() => $"Lig: {this.Lig?.LigUrl}, {this.Lig?.CallbackUrl}\n" +
            $"Pcat: {this.PcatExport?.Url}\n" +
            $"InstalledBase: {this.InstalledBase?.Url}\n" +
            $"CustomerSearch: {this.CustomerSearch?.Url}\n" +
            $"GetNBA:{this.GetNBA?.Url}\n +" +
            $"ProcessFeedback:{this.ProcessFeedback?.Url}";
    }
}
