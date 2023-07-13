namespace Light.Easy.Web.Log.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Web.Log.Domain;

    public interface ILogWebRequestRepository
    {
        Task<LogWebRequest> Add(LogWebRequest entity);
    }
}
