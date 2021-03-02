namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using Light.Easy.Osf.Domain.SessionModels;
    using System.Threading.Tasks;

    public interface ISessionService
    {
        Task<ResponseObj> FindSession(RequestObj input);

        Task<ResponseObj> SetSession(RequestObj input);
    }
}
