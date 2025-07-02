namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Newtonsoft.Json;
    using System;
    using System.ComponentModel.DataAnnotations.Schema;

    public class TanDTO : BaseModelSessionContext<string>, IContainsError, IContainsSession
    {
        [JsonIgnore]
        public new string Id { get; set; }

        public string Code { get; set; }

        public string Username { get; set; }

        /// <summary>
        /// The current status of the user.
        /// </summary>
        public int TypeId { get; set; }

        public string Target { get; set; }

        [NotMapped]
        public EUserStatus Type { get { return (EUserStatus)this.TypeId; } set { this.TypeId = (int)value; } }

        public DateTime? ValidUntil { get; set; }
    }
}
