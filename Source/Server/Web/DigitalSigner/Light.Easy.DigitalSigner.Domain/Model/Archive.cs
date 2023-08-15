namespace Light.Easy.DigitalSigner.Domain.Model
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    public class Archive
    {
        public string BranchId { get; set; }

        public string SessionId { get; set; }

        public string InterfaceVersion { get; set; } = "1.0";

        [JsonProperty("LOB")]
        public string Lob { get; set; } = "VF-MF";

        public IEnumerable<ArchiveFile> SessionFiles { get; set; }
    }

    public class ArchiveFile
    {
        public bool IsHeader { get; set; }

        public string FileName { get; set; }

        public string BinaryData { get; set; }
    }
}
