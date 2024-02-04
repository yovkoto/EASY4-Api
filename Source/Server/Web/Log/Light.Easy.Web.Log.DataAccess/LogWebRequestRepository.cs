namespace Light.Easy.Web.Log.DataAccess
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Web.Log.Abstractions;
    using Light.Easy.Web.Log.Domain;

    public class LogWebRequestRepository : ILogWebRequestRepository
    {
        public LogWebRequestRepository()
        {
        }

        public Task<LogWebRequest> Add(LogWebRequest entity) => throw new System.NotImplementedException();
    }
}
