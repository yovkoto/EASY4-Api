namespace Light.Easy.Store.DataAccess.Abstractions
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data;

    public interface IHardwareService : IReadService<Hardware, int>
    {
    }
}
