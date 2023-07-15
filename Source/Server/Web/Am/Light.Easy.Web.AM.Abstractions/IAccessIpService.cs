namespace Light.Easy.Web.AM.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data.DTO;

    public interface IAccessIpService : IReadWriteService<AccessIpDTO>
    {
        Task<AccessIpDTO> GetByIp(string ip);
    }
}
