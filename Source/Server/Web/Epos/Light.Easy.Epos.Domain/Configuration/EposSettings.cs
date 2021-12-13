namespace Light.Easy.Epos.Domain.Configuration
{
    public class EposSettings
    {
        public string ServerUrl { get; set; }

        public string UserId { get; set; }

        public string UserPassword { get; set; }

        public string FileEncoding { get; set; }

        public bool Compressed { get; set; }

        public string ClientSoftwareId { get; set; }

        public string ClientIp { get; set; }

        public int EposDelayCheckResponseSecs { get; set; }

        public int EposTimeoutRequestSecs { get; set; }

        public string ClientMacAddress { get; set; }

        public bool CopyResponseFiles { get; set; }

        public CopyResponseFileSettings CopySettings { get; set; }
    }
}
