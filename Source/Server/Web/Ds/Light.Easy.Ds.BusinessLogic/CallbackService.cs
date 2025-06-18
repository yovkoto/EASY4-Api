namespace Light.Easy.Ds.BusinessLogic
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common.Attributes;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Common.Utils;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Runtime.CompilerServices;
    using System.Text;
    using System.Threading.Tasks;

    public class CallbackService : ICallbackService
    {
        private readonly IBrandApiService api;

        public CallbackService(IBrandApiService api)
        {
            this.api = api;
        }

        public async Task<NetResult> Deliver(DsCallbackModel model) =>
            await this.api.RunLogAsync(new NetRequest()
            {
                Url = model.CallbackUrl,
                Method = System.Net.Http.HttpMethod.Post,
                Data = JsonHelper.Serialize(model, JsonHelper.LogReduced)
            });
    }

    public interface ICallbackService
    {
        Task<NetResult> Deliver(DsCallbackModel model);
    }

    public class DsCallbackModel
    {
        [LogReduce(LogLength = true)]
        public string Pdf { get; set; }

        public string OrderId { get; set; }

        public string CallbackUrl { get; set; }

        public bool SecurityCheckFailed { get; set; }
    }
}
