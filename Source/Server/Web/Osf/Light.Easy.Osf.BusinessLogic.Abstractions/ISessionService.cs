namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Osf.Domain.SessionModels;

    public interface ISessionService
    {
        Task<ResponseCacheModel> FindSession(string id);

        Task<ResponseCacheModel> SetSession(string id);

        Task RemoveSession(string id);
    }
}
