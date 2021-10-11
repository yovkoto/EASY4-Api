using Light.Easy.Domain.DataAccess.Abstractions;
using Light.Easy.Web.Log.Domain;

namespace Light.Easy.Web.Log.Abstractions
{
    public interface IBusMessageRepository : IReadWriteRepository<BusMessageEntity, string>
    {

    }
}
