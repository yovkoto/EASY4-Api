namespace Light.Easy.Web.AM.Abstractions
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Web.Am.Domain;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IAccessIpService : IReadWriteService<AccessIpDTO>
    {
        Task<AccessIpDTO> GetByIp(string ip);

        Task<IEnumerable<AccessIp>> GetByAccountIdAndApplicationId(string accountId, Guid applicationId);
    }
}
