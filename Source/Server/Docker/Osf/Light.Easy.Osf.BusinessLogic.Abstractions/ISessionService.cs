namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using Light.Easy.Osf.Domain.SessionModels;
    using System.Threading.Tasks;

    public interface ISessionService
    {
        Task<object> FindSession(RequestObj input);

        Task<string> SetSession(RequestObj input);
    }
}
