namespace Light.Easy.Web.Log.DataAccess
{
    using System.Threading.Tasks;
    using Light.Easy.Web.Log.Abstractions;
    using Light.Easy.Web.Log.Domain;

    public class LogWebRequestRepository : ILogWebRequestRepository
    {
        public LogWebRequestRepository()
        {
        }

        public Task<LogWebRequest> Add(LogWebRequest entity) => throw new System.NotImplementedException(); // TODO
    }
}
