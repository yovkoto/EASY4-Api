namespace Light.Easy.Gateway.Domain.ElasticSearch
{
    using Light.Easy.Domain.Shared.Models;

    public class KibanaRequestModel : FilterCriteriaPagination
    {
        public string Level { get; set; } = string.Empty;
    }
}
