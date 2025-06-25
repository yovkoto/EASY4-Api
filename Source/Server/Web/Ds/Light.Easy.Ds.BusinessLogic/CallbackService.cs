namespace Light.Easy.Ds.BusinessLogic
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common.Attributes;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Ds.Domain.Model;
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
}
