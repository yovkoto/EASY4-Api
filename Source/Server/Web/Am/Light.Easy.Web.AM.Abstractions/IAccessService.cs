namespace Light.Easy.Web.Am.Abstractions
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Web.AM.Domain;
    using Microsoft.AspNetCore.Http;

    public interface IAccessService
    {
        Task<IEnumerable<AccountFitLevel>> GetAccounts(EasyPrincipal user, string token, string applicationKey, string ip);

        Task<CheckExternalCm> CheckCmExternalAccess(string userToken, string userIp);
    }
}
