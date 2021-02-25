namespace Light.Easy.Osf.Domain
{
    public class LigSettings
    {
        public string StoragePath { get; set; }

        public string LigUrl { get; set; }

        public string CallbackUrl { get; set; }

        public LigCertSettings Certificate { get; set; }
    }
}
