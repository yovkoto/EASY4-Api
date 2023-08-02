namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class TanDTO : BaseModelSessionContext<string>, IContainsError, IContainsSession
    {
        [JsonIgnore]
        public new string Id { get; set; }

        public string Code { get; set; }

        public string Username { get; set; }

        /// <summary>
        /// The current status of the user
        /// </summary>
        public int TypeId { get; set; }

        public DateTime? ValidUntil { get; set; }
    }
}
