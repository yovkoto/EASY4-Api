namespace Light.Easy.Store.DataAccess.Abstractions
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.DataAccess.Abstractions;

    public interface IHardwareRepository : IReadRepository<Hardware, int>
    {
    }
}
