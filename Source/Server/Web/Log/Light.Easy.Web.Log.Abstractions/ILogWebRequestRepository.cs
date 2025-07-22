namespace Light.Easy.Web.Log.Abstractions
{
    using Light.Easy.Domain.Shared.Models;
    using System.Threading.Tasks;

    public interface ILogWebRequestRepository
    {
        Task<LogWebRequest> Add(LogWebRequest entity);
    }
}
