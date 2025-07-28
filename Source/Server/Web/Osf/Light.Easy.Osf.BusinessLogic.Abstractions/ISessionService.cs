namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using Light.Easy.Osf.Domain.SessionModels;
    using System.Threading.Tasks;

    public interface ISessionService
    {
        Task<ResponseCacheModel> FindSession(string id);

        Task<ResponseCacheModel> SetSession(string id);

        Task RemoveSession(string id);
    }
}
