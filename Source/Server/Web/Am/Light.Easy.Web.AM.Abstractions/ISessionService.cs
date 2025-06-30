namespace Light.Easy.Web.AM.Abstractions
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Web.Am.Domain;
    using System;
    using System.Threading.Tasks;

    public interface ISessionService : IReadWriteService<SessionDTO>
    {
        Task<SessionDTO> Start(SessionDTO model, Action<Session> apply);

        Task<SessionDTO> Complete(Guid id);

        Task<SessionDTO> Finish(Guid id);

        Task<Session> GetByKeyAsSession(params object[] keyValues);

        Task Update(Session session);
    }
}
