namespace Light.Easy.Web.AM.Abstractions
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data.DTO;
    using System;
    using System.Threading.Tasks;

    public interface IAccessTokenService : IReadWriteService<AccessTokenDTO>
    {
        Task<bool> TokenIsValid(Guid userId, string token, string applicationKey);

        Task<bool> TokenIsValidByAccountId(string accountId, string token, string applicationKey);
    }
}
