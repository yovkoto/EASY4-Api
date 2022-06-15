namespace Light.Easy.Web.Log.DataAccess
{
    using Light.Easy.Web.Log.Abstractions;
    using Light.Easy.Web.Log.Domain;
    using System.Threading.Tasks;

    public class LogWebRequestRepository : ILogWebRequestRepository
    {
        public LogWebRequestRepository() { }

        public Task<LogWebRequest> Add(LogWebRequest entity) => throw new System.NotImplementedException(); // TODO
    }
}
