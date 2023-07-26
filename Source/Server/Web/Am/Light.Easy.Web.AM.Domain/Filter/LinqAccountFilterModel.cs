namespace Light.Easy.Web.AM.Domain.Filter
{
    using Light.Easy.Domain.Shared.Models.Filter;

    public class LinqAccountFilterModel : ILinqFilterResponseModel
    {
        public string Id { get; set; }

        public string VoidL1 { get; set; }

        public string VoidL2 { get; set; }
    }
}
