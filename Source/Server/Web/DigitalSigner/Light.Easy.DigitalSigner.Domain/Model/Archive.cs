namespace Light.Easy.DigitalSigner.Domain.Model
{
    using System;
    using System.Collections.Generic;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Attributes;
    using Light.Easy.Domain.Common.Vodafone;
    using Light.Easy.Models.DTO.Booking;
    using Newtonsoft.Json;

    public class Archive
    {
        [JsonObject]
        public class ArchiveJson
        {
            public string SessionId { get; set; }
        }

        public static readonly string LobMobile = "VF-MF";
        public static readonly string LobBroadband = "VF-FN";

        public Archive()
        {
            this.SesssionFiles = new List<ArchiveFile>();

            this.Timestamp = DateTime.Now;
        }

        public Archive(OrderDTO order)
            : this()
        {
            this.Order = order;

            var vf = VodafoneUsername.Parse(order.Creator);

            this.SessionId = this.GetSessionId(vf.Username);

            this.BranchId = vf.Void;

            if (order.BrandId == Constants.BrandKeys.Vodafone)
            {
                this.Lob = Archive.LobMobile;
            }
            else if (order.BrandId == Constants.BrandKeys.Dsl)
            {
                this.Lob = Archive.LobBroadband;
            }
            else
            {
                throw new Easy.Domain.Shared.Error.EasyException(Constants.ErrorCodes.Container.DigitalSign.BrandNotImplemented);
            }
        }

        public ArchiveJson GetLog()
        {
            return new ArchiveJson()
            {
                SessionId = this.SessionId
            };
        }

        [JsonIgnore]
        public DateTime Timestamp { get; private set; }

        public string BranchId { get; set; }

        public string SessionId { get; set; }

        public string InterfaceVersion { get; set; } = "1.0";

        [JsonProperty(PropertyName = "LOB")]
        public string Lob { get; set; }

        public IList<ArchiveFile> SesssionFiles { get; set; }

        public void AddFile(ArchiveFile file) => this.SesssionFiles.Add(file);

        [JsonIgnore]
        private OrderDTO Order { get; set; }

        private string GetSessionId(string username) => $"{this.Timestamp.ToString(Defaults.ParesArchiveTimestamp)}_{username}_{Constants.General.EasyPortal.ToUpper()}";
    }

    public class ArchiveFile
    {
        public string IsHeader { get; set; }

        public string FileName { get; set; }

        [LogReduce(LogLength = true)]
        public string BinaryData { get; set; }
    }
}
