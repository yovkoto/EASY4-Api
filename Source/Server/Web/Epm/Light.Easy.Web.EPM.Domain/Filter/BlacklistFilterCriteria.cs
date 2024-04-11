namespace Light.Easy.Web.EPM.Domain.Filter
{
    using Light.Easy.Domain.Shared.Models;

    public class BlacklistFilterCriteria : FilterCriteriaPagination
    {
        public string BrandId { get; set; }
    }
}
