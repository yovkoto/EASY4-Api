
using Light.Easy.Domain.Security;
using Light.Easy.Bridge.Domain.Response;
using Light.Easy.Domain.Common.Interfaces;
using Light.Easy.Brand.Abstractions;
using System.Threading.Tasks;
using System.Collections.Concurrent;

namespace Light.Easy.Bridge.Abstractions
{
    public interface IBridgeService : IContainerService
    {
        Task<ConcurrentBag<IApiResponse<BridgeResponseModel>>> Send(OperationContext context);
    }
}
