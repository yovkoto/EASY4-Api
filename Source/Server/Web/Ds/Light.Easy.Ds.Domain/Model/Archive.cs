namespace Light.Easy.Ds.Domain.Model
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Attributes;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Common.Vodafone;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Ds.Domain.Constants;
    using Light.Easy.Models.DTO.Booking;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using static Light.Easy.Domain.Common.Constants;

    public class Archive() : IJsonLog, IArchiveLog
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
                Constants.BrandKeys.Dsl2 => LobBroadband,
                Constants.BrandKeys.Tivano => LobBroadband,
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

        /// <summary>
        /// will be used for kibana logging with reduced info.
        /// </summary>
        /// <returns>object or IList<ArchiveFile>.</returns>
        public object CleanSessionFiles()
        {
            try
            {
                IList<ArchiveFile> result = new List<ArchiveFile>();
                foreach (var item in this.SesssionFiles)
                {
                    ArchiveFile archiveFile = new ArchiveFile();
                    archiveFile.IsHeader = item.IsHeader;
                    archiveFile.FileName = item.FileName;

                    if (item.IsHeader)
                    {
                        byte[] bytes = Convert.FromBase64String(item.BinaryData);
                        string xml = Encoding.UTF8.GetString(bytes);
                        archiveFile.BinaryData = xml;
                    }
                    else
                    {
                        archiveFile.BinaryData = "Azure portal - easy4filesprod - idnow folder";
                    }

                    result.Add(archiveFile);
                }

                return result;
            }
            catch (Exception e)
            {
                throw new EasyException(ErrorCodes.Container.Ds.DSArchiveFileCleaningError);
            }
        }
    }

    public class ArchiveFile
    {
        /// <summary>
        /// Used for internal needs. Wont be sent to archive.
        /// </summary>
        [JsonIgnore]
        public EDocumentType Type { get; set; }

        public bool IsHeader { get; set; }

        public string FileName { get; set; }

        [JsonIgnore]
        public EDocumentType Type { get; set; }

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