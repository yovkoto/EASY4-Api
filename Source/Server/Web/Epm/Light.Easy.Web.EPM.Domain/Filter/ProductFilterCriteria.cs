namespace Light.Easy.Web.EPM.Domain.Filter
{
    using Light.Easy.Domain.Shared.Models;

    public class ProductFilterCriteria : FilterCriteriaPagination
    {
        public int BrandId { get; set; }
    }
}
