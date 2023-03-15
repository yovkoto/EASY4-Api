namespace Light.Easy.Web.AM.Domain.Filter
{
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Models;
    using System.Collections.Generic;

    public class UserSubFilterCriteria : FilterCriteriaPagination
    {
        public string Source { get; set; }

        public string Target { get; set; }
    }

    public class UserSubFilterResponse : FilterResponse
    {
        public IEnumerable<UserSubstitutionDTO> UserSubstitutions { get; set; }
    }
}
