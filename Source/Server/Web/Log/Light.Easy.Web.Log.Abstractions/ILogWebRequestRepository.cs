namespace Light.Easy.Web.Log.Abstractions
{
    using Light.Easy.Web.Log.Domain;
    using System.Threading.Tasks;

    public interface ILogWebRequestRepository
    {
        Task<LogWebRequest> Add(LogWebRequest entity);
    }
}
