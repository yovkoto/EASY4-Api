namespace Light.Easy.Web.EPM.Abstractions
{
    using Light.Easy.Domain.DataAccess.Abstractions;
    using Light.Easy.Web.EPM.Domain;

    public interface IBlacklistRepository : IReadWriteRepository<Blacklist>
    {
    }
}
