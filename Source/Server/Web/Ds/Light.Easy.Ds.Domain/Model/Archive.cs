namespace Light.Easy.Ds.Domain.Model
{
    using System;
    using System.Collections.Generic;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Attributes;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Common.Vodafone;
    using Light.Easy.Ds.Domain.Constants;
    using Light.Easy.Models.DTO.Booking;
    using Newtonsoft.Json;

    public class Archive() : IJsonLog
    {
        private static readonly string LobMobile = "VF-MF";
        private static readonly string LobBroadband = "VF-FN";
        private static readonly string LobTv = "VF-TV";

        public Archive(OrderDTO order)
            : this()
        {
            VodafoneUsername vf = VodafoneUsername.Parse(order.Creator);
            this.Order = order;
            this.SessionId = this.GetSessionId(vf.Username);
            this.BranchId = vf.Void;

            this.Lob = order.BrandId switch
            {
                Constants.BrandKeys.Vodafone => LobMobile,
                Constants.BrandKeys.VodafoneBusiness => LobMobile,
                Constants.BrandKeys.Dsl => LobBroadband,
                Constants.BrandKeys.Cable => LobBroadband,
                Constants.BrandKeys.Cable2 => LobBroadband,
                Constants.BrandKeys.Otelo => LobMobile,
                Constants.BrandKeys.Unity => LobBroadband,
                _ => throw new Easy.Domain.Shared.Error.EasyException(Constants.ErrorCodes.Container.Ds.BrandNotImplemented)
            };
        }

        [JsonIgnore]
        public DateTime Timestamp { get; private set; } = DateTime.Now;

        public string BranchId { get; set; }

        public string SessionId { get; set; }

        public string InterfaceVersion { get; set; } = "1.0";

        [JsonProperty(PropertyName = "LOB")]
        public string Lob { get; set; }

        /// <summary>
        /// The typo SSS is correct. NAme of property is wrong on the remote side. !!! dont change.
        /// </summary>
        public IList<ArchiveFile> SesssionFiles { get; } = new List<ArchiveFile>();

        [JsonIgnore]
        public OrderDTO Order { get; }

        public void AddFile(ArchiveFile file) => this.SesssionFiles.Add(file);

        /// <summary>
        /// Returns the archive filename.
        /// </summary>
        /// <returns>Format: archive-orderid.json.</returns>
        public string GetFilename() => $"archive-{this.Order.Id.ToString().ToLower()}{Constants.FileExtension.DotJson}";

        public Dictionary<string, object> GetProperties()
        {
            return new Dictionary<string, object>()
            {
                { nameof(this.SessionId), this.SessionId }
            };
        }

        private string GetSessionId(string username) => $"{this.Timestamp.ToString(Defaults.ParesArchiveTimestamp)}_{username}_{Constants.General.EasyPortal.ToUpper()}";
    }

    public class ArchiveFile
    {
        public bool IsHeader { get; set; }

        public string FileName { get; set; }

        [LogReduce(LogLength = true)]
        public string BinaryData { get; set; }
    }

    public class ArchiveModel
    {
        public Guid OrderId { get; set; }

        public EDsBackups Backup { get; set; }

        public string Username { get; set; }
    }
}
