namespace Light.Easy.Web.AM.Domain.Filter
{
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Models;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class UserFilterCriteria : FilterCriteriaPagination
    {
        public int StatusId { get; set; }

        public int TypeId { get; set; }
    }

    public class UserFilterResponse : FilterResponse
    {
        [JsonIgnore]
        public IList<UserFit> TempSet { get; set; }
        public List<UserDTO> Users { get; set; }
    }

    public class UserFit
    {
        public Guid Id { get; set; }

        public string StatusCode { get; set; }

        public string Username { get; set; }
    }
}
