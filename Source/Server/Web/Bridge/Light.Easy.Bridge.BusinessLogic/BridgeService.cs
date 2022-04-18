namespace Light.Easy.Bridge.BusinessLogic
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Bridge.Abstractions;
    using Light.Easy.Bridge.Domain.Model;
    using Light.Easy.Bridge.Domain.Request;
    using Light.Easy.Bridge.Domain.Response;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Web.Log.Domain;
    using Light.Easy.Web.Log.Domain.Messages;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using Serilog;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    public class BridgeService : IBridgeService
    {
        private readonly ILogger<BridgeService> logger;
        private readonly IBridgeApiService apiService;
        private readonly IBus bus;

        public BridgeService(ILogger<BridgeService> logger,
            IBus bus,
            IBridgeApiService apiService)
        {
            this.logger = logger;
            this.apiService = apiService;
            this.bus = bus;
        }

        public async Task<string> Send(OperationContext context)
        {
            List<IApiRequest> requests = new List<IApiRequest>();

            var bridges = context.Model as Bridges;

            // 2022-04-04 sm multiple evtl. in the future 
            if (bridges.Messages.Count > 1)
            {
                throw new EasyException(ErrorCodes.Container.Gateway.SingleSmsAllowed);
            }

            bridges.Messages?.ForEach(x =>
            {
                var cnt = context.Clone(x);
                requests.Add(this.PrepareRequest(new BridgeRequest(cnt)));
            });


            var bag = await this.apiService.RunParallelAsync<BridgeResponse, BridgeResponseModel>(requests);
            IApiResponse<BridgeResponseModel> response;

            var resp = string.Empty;

            while (!bag.IsEmpty)
            {
                if (bag.TryTake(out response))
                {
                    if (!response.Ok)
                    {
                        resp += $"Smes:{(response.Error.Inner as Sms)?.Mobile} " +
                           $"State:";
                        resp += $"Error:{response.Error.Status}/{response.Error.Detail.Text} - ";
                    }
                    else
                    {
                        var sms = response.Result.Request.Data as Sms;
                        var message = MappingProfile.MapperInstance.Map<SendMessageLogEntity>(sms);
                        await this.bus.Publish<ISendMessageLog>(message);
                        logger.LogInformation(message.MessageType.ToString() + " send.");
                        resp += $"Smes:{(response.Result.Request.Data as Sms)?.Mobile} " +                           //$"Email:{(response.Result.Request.Data as Mail)?.Email} " +
                           $"State:";
                        resp += $"{response.Result.Raw} - ";
                    }
                }
            }

            return resp;
        }

        IApiRequest PrepareRequest(IApiRequest request)
        {
            return request;
        }
    }
}
