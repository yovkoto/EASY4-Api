namespace Light.Easy.Bridge.BusinessLogic
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Bridge.Abstractions;
    using Light.Easy.Bridge.Domain.Model;
    using Light.Easy.Bridge.Domain.Request;
    using Light.Easy.Bridge.Domain.Response;
    using Light.Easy.Domain.Security;
    using Serilog;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public class BridgeService : IBridgeService
    {
        private readonly IBridgeApiService bridgeApiService;
        public BridgeService(
            IBridgeApiService bridgeApiService)
        {
            this.bridgeApiService = bridgeApiService;
        }
        public async Task<ConcurrentBag<IApiResponse<BridgeResponseModel>>> Send(OperationContext context)
        {
            List<IApiRequest> requests = new List<IApiRequest>();
            var bridges = context.Model as Bridges;

            bridges.Smeses?.ForEach(x =>
            {
                var cnt = context.Clone(x);
                requests.Add(this.PrepareRequest(new BridgeRequest(cnt)));
            });
            bridges.Emails?.ForEach(x =>
            {
                var cnt = context.Clone(x);
                requests.Add(this.PrepareRequest(new BridgeRequest(cnt)));
            });

            return await this.bridgeApiService.RunAsync<BridgeResponse, BridgeResponseModel>(requests);
        }
        IApiRequest PrepareRequest(IApiRequest request)
        {
            return request;
        }

    }
}
