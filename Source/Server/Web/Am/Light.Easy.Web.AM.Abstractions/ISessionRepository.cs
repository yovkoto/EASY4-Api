namespace Light.Easy.Web.AM.Abstractions
{
    using Light.Easy.Domain.DataAccess.Abstractions;
    using Light.Easy.Web.Am.Domain;

    public interface ISessionRepository : IReadWriteRepository<Session>
    {
    }
}
