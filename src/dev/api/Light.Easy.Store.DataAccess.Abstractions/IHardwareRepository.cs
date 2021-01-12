namespace Light.Easy.Store.DataAccess.Abstractions
{
    using Light.Easy.Core.DataAccess.Abstractions;
    using Light.Easy.Store.Domain;

    public interface IHardwareRepository : IReadRepository<Hardware, int>
    {
    }
}
