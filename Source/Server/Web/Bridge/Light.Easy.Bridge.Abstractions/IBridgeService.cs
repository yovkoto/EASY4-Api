
using Light.Easy.Domain.Security;
using Light.Easy.Bridge.Domain.Response;
using Light.Easy.Domain.Common.Interfaces;
using System.Threading.Tasks;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace Light.Easy.Bridge.Abstractions
{
    public interface IBridgeService : IContainerService
    {
        Task<BlockingCollection<BridgeSmsResponseModel>> SendAsyncParallel(OperationContext context);
        List<BridgeSmsResponseModel> Send(OperationContext context);
    }
}
