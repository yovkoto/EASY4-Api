namespace Light.Easy.Web.AM.Domain.Filter
{
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Web.AM.Domain.Enums;

    public class GroupFilterCriteria : FilterCriteriaPagination
    {
        public EGroupType? TypeId { get; set; }
    }
}