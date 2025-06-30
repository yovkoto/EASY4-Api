namespace Light.Easy.EPM.DataAccess.Abstractions
{
    using System.Threading.Tasks;

    public interface IRvnService
    {
        Task<object> GetData();
    }
}