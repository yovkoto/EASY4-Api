
namespace Light.Easy.Bridge.Abstractions
{
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Bridge.Domain.Response;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Security;

    public interface IBridgeService : IContainerService
    {
        Task<BlockingCollection<BridgeSmsResponseModel>> SendAsyncParallel(OperationContext context);

        List<BridgeSmsResponseModel> Send(OperationContext context);
    }
}
