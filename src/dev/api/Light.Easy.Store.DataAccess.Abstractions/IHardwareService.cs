namespace Light.Easy.Store.DataAccess.Abstractions
{
    using Light.Easy.Core.Abstractions;
    using Light.Easy.Store.Domain;

    public interface IHardwareService : IReadService<Hardware, int>
    {
    }
}
