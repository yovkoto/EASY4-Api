namespace Light.Easy.Domain.Shared.GlobalConfigSettings.EposConfigSettings
{
    public class EposSettings
    {
        public bool IsMasterNode { get; set; }

        public string ServerUrl_work { get; set; }

        public string ServerUrl { get; set; }

        public string UserId { get; set; }

        public string UserPassword { get; set; }

        public string FileEncoding { get; set; }

        public bool Compressed { get; set; }

        public string ClientSoftwareId { get; set; }

        public string ClientIp { get; set; }

        public int EposDelayCheckResponseSecs { get; set; }

        public int EposDelayNightlyCheckResponseSecs { get; set; }

        public string ClientMacAddress { get; set; }

        public string CallbackUrl { get; set; }
    }
}
