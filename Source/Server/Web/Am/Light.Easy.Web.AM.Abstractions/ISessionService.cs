namespace Light.Easy.Web.AM.Abstractions
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Web.Am.Domain;
    using Light.Easy.Web.Am.Domain.DTO;
    using Light.Easy.Web.AM.Domain.Models;
    using System;
    using System.Threading.Tasks;

    public interface ISessionService : IReadWriteService<SessionDTO>
    {
        Task<SessionDTO> Start(SessionDTO model, Action<Session> apply);
        Task<Session> GetByKeyAsSession(params object[] keyValues);
        Task Update(Session session);
    }
}
