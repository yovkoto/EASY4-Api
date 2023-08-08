namespace Light.Easy.Web.EPM.Domain.Filter
{
    using Light.Easy.Domain.Shared.Models.Filter;

    public class LinqProductFilterModel : ILinqFilterResponseModel
    {
        public string Id { get; set; }

        public string BrandName { get; set; }

        public int BrandId { get; set; }

        public string Name { get; set; }
    }
}
