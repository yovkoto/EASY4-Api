namespace Light.Easy.Bridge.BusinessLogic
{
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Net;
    using System.Threading.Tasks;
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
    using Newtonsoft.Json;
    using static Light.Easy.Domain.Common.Constants;

    public class BridgeService : IBridgeService
    {
        private readonly ILogger<BridgeService> logger;
        private readonly IBridgeApiService apiService;
        private readonly IBus bus;

        public BridgeService(
            ILogger<BridgeService> logger,
            IBus bus,
            IBridgeApiService apiService)
        {
            this.logger = logger;
            this.apiService = apiService;
            this.bus = bus;
        }

        public List<BridgeSmsResponseModel> Send(OperationContext context)
        {
            List<IApiRequest> requests = new List<IApiRequest>();

            var bridges = context.Model as Bridges;

            if (bridges == null)
            {
                throw new EasyException(ErrorCodes.Container.Gateway.BridgesIsNull);
            }
            else
            {
                this.logger.LogInformation($"Briges received: {JsonConvert.SerializeObject(bridges.Messages)}");
            }

            // 2022-04-04 sm multiple evtl. in the future
            if (bridges.Messages.Count > 1)
            {
                throw new EasyException(ErrorCodes.Container.Gateway.SingleSmsAllowed);
            }

            var lstresp = new List<BridgeSmsResponseModel>();

            bridges.Messages?.ForEach(x =>
            {
                var cnt = context.Clone(x);

                var response = this.apiService
                    .Run<BridgeResponse, BridgeResponseModel>(this.PrepareRequest(new BridgeRequest(cnt)));

                var rm = new BridgeSmsResponseModel();

                if (!response.Ok || (response.Result != null && response.Result.Raw != null && response.Result.Raw.IndexOf("\"error\"") > 0))
                {
                    // rm.Error = true;
                    if (response.Error != null)
                    {
                        rm.Text = response.Error.Detail.Text;
                        rm.Recipient = (response.Error.Inner as BridgeBase)?.Target;
                        rm.Status = response.Error.Status;
                    }
                    else
                    {
                        rm.Text = response.Result.Raw;
                        rm.Recipient = (response.Result.Request.Data as BridgeBase)?.Target;
                        rm.Status = (int)HttpStatusCode.UnprocessableEntity;
                    }

                    lstresp.Add(rm);
                }
                else
                {
                    var smses = response.Result.Request.Data as BridgeBase;
                    var message = MappingProfile.MapperInstance.Map<SendMessageLogEntity>(smses);
                    this.bus.Publish<ISendMessageLog>(message);
                    this.logger.LogInformation(message.MessageType.ToString() + " send.");

                    // rm.Error = false;
                    // rm.Text = response.Result.Raw;
                    rm.Status = (int)HttpStatusCode.OK;
                    rm.Recipient = (response.Result.Request.Data as BridgeBase)?.Target;
                    lstresp.Add(rm);
                }
            });

            return lstresp;
        }

        public async Task<BlockingCollection<BridgeSmsResponseModel>> SendAsyncParallel(OperationContext context)
        {
            List<IApiRequest> requests = new List<IApiRequest>();

            var bridges = context.Model as Bridges;

            bridges.Messages?.ForEach(x =>
            {
                var cnt = context.Clone(x);
                requests.Add(this.PrepareRequest(new BridgeRequest(cnt)));
            });

            var bag = await this.apiService.RunParallelAsync<BridgeResponse, BridgeResponseModel>(requests);
            IApiResponse<BridgeResponseModel> response;
            var lstresp = new BlockingCollection<BridgeSmsResponseModel>(); // use BC to add data in a singele list/collection
            while (!bag.IsEmpty)
            {
                if (bag.TryTake(out response))
                {
                    var rm = new BridgeSmsResponseModel();
                    if (!response.Ok)
                    {
                        rm.Error = true;
                        rm.Text = response.Error.Detail.Text;
                        rm.Recipient = (response.Error.Inner as Sms)?.Mobile;
                        rm.Status = response.Error.Status;
                        lstresp.Add(rm);
                        await Task.Delay(100);
                    }
                    else
                    {
                        var smses = response.Result.Request.Data as Sms;
                        var message = MappingProfile.MapperInstance.Map<SendMessageLogEntity>(smses);
                        await this.bus.Publish<ISendMessageLog>(message);
                        this.logger.LogInformation(message.MessageType.ToString() + " send.");

                        rm.Error = false;
                        rm.Text = response.Result.Raw;
                        rm.Recipient = (response.Result.Request.Data as Sms)?.Mobile;
                        lstresp.Add(rm);
                    }
                }
            }

            return lstresp;
        }

        private IApiRequest PrepareRequest(IApiRequest request)
        {
            return request;
        }
    }
}
