namespace Light.Easy.Epos.Domain.Configuration
{
    using Light.Easy.Domain.Common.Enums;

    public class EposSettings
    {
        public string ServerUrl { get; set; }

        public string UserId { get; set; }

        public string UserPassword { get; set; }

        public string FileEncoding { get; set; }

        public bool Compressed { get; set; }

        /// <summary>
        /// if true an copy of xml will be stored to azure/epos-output.
        /// </summary>
        public bool StoreArchive { get; set; }

        /// <summary>
        /// if true an copy of pdf will be stored to azure/contracts.
        /// </summary>
        public bool StoreContract { get; set; }

        public string ClientSoftwareId { get; set; }

        public string ClientIp { get; set; }

        public int EposDelayCheckResponseSecs { get; set; }

        public int? EposDelayNightlyCheckResponseSecs { get; set; }

        public string ClientMacAddress { get; set; }

        /// <summary>
        /// When true this node is used to check responses from the Epos Server with timeout set to => EposDelayCheckResponseSecs.
        /// </summary>
        public bool IsMasterNode { get; set; }

        public string CallbackUrl { get; set; }

        public EServiceStatus Status { get; set; }
    }
}
