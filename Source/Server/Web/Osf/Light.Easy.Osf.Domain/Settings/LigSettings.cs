namespace Light.Easy.Osf.Domain.Settings
{
    public class LigSettings
    {
        public string LigUrl { get; set; }

        public string CallbackUrl { get; set; }

        public LigCertSettings Certificate { get; set; }
    }
}
