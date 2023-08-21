namespace Light.Easy.Shop.Domain.Filter
{
    using Light.Easy.Domain.Shared.Models;

    public class OrderFilterCriteria : FilterCriteriaPagination
    {
        public int StatusId { get; set; }

        public string RegionId { get; set; }
    }
}
