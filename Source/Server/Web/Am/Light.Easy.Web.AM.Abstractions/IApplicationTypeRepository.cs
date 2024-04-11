namespace Light.Easy.Web.Am.Abstractions
{
    using Light.Easy.Domain.DataAccess.Abstractions;
    using Light.Easy.Web.Am.Domain;
    using System.Threading.Tasks;

    public interface IApplicationTypeRepository : IReadWriteRepository<ApplicationType>
    {
        Task<ApplicationType> GetApplicationByAppKey(string key);
    }
}
