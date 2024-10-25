namespace Light.Easy.EPM.DataAccess.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Web.EPM.Domain;

    public interface IRvnService
    {
        Task<RvnModel> GetData();
    }
}