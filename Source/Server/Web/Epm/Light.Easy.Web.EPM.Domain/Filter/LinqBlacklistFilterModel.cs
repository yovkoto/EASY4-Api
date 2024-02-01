namespace Light.Easy.Web.EPM.Domain.Filter
{
    using Light.Easy.Domain.Shared.Models.Filter;

    public class LinqBlacklistFilterModel : ILinqFilterResponseModel
    {
        public int Id { get; set; }

        public string BrandId { get; set; }

        public int TypeId { get; set; }

        public string Key { get; set; }
    }
}
