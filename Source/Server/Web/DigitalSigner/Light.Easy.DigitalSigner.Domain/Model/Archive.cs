namespace Light.Easy.DigitalSigner.Domain.Model
{
    using System;
    using System.Collections.Generic;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Vodafone;
    using Newtonsoft.Json;

    public class Archive
    {
        public Archive()
        {
            this.SessionFiles = new List<ArchiveFile>();

            this.Timestamp = DateTime.Now;
        }

        public Archive(string username)
            : this()
        {
            var vf = VodafoneUsername.Parse(username);

            this.SessionId = this.GetSessionId(vf.Username);

            this.BranchId = vf.Void;
        }

        public DateTime Timestamp { get; private set; }

        public string BranchId { get; set; }

        public string SessionId { get; set; }

        public string InterfaceVersion { get; set; } = "1.0";

        [JsonProperty("LOB")]
        public string Lob { get; set; } = "VF-MF";

        public IList<ArchiveFile> SessionFiles { get; set; }

        public void AddFile(ArchiveFile file) => this.SessionFiles.Add(file);

        private string GetSessionId(string username) => $"{this.Timestamp.ToString(Defaults.ParesArchiveTimestamp)}_{username}_EASYPORTAL";
    }

    public class ArchiveFile
    {
        public bool IsHeader { get; set; }

        public string FileName { get; set; }

        public string BinaryData { get; set; }
    }
}
