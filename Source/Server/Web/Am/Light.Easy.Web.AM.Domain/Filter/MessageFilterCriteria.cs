namespace Light.Easy.Web.AM.Domain.Filter
{
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Web.AM.Domain.DTO;
    using Light.Easy.Web.AM.Domain.Enums;
    using System;
    using System.Collections.Generic;
    using System.Text.Json.Serialization;

    public class MessageFilterCriteria : FilterCriteriaPagination
    {
        public EMessageType TypeId { get; set; }
    }

    public class MessageFilterResponse : FilterResponse
    {
        [JsonIgnore]
        public IList<TemporaryMessageDbResponse> TempSet { get; set; }

        public List<MessageDTO> Messages { get; set; }
    }

    public class TemporaryMessageDbResponse
    {
        public Guid Id { get; set; }
    }
}
