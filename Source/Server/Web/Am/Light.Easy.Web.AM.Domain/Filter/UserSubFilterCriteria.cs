namespace Light.Easy.Web.AM.Domain.Filter
{
    using System.Collections.Generic;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Models;

    public class UserSubFilterCriteria : FilterCriteriaPagination
    {
    }

    public class UserSubFilterResponse : FilterResponse
    {
        public IEnumerable<UserSubstitutionDTO> UserSubstitutions { get; set; }
    }
}
