namespace Light.Easy.Web.Log.Domain.ElasticSearch
{
    using System.Threading.Tasks;

    public interface IElasticsearch
    {
        Task<string> GetKibanaData(string indexName, string size);
    }
}
