namespace Light.Easy.Web.Log.DataAccess
{
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Web.Log.Abstractions;
    using System.Threading.Tasks;

    public class LogWebRequestRepository : ILogWebRequestRepository
    {
        public LogWebRequestRepository()
        {
        }

        public Task<LogWebRequest> Add(LogWebRequest entity) => throw new System.NotImplementedException();
    }
}
