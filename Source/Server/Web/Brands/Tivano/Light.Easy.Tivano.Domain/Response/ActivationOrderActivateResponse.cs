namespace Light.Easy.Tivano.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Error;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class ActivationOrderActivateResponse : TivanoBaseResponse, IApiAfterApply, IApiResponse<ActivationOrderActivateResponseRaw>
    {
        public new ActivationOrderActivateResponseRaw Data { get; set; }

        public void ApplyAfter(IApiRequest request)
        {
            // in general here based on status we need to append errors upon step activate 
            // or okay response, for now the api has a problem we never  get an okay response 
            // it is always invalid to do on MVB and TG side
        }
    }

    public class ActivationOrderActivateResponseRaw : IContainsError
    {
        [JsonProperty("orderstatus")]
        public OrderStatus OrderStatus { get; set; }
        public string ContractId { get; set; }
        public EasyException Error { get; set; }
        public string ExternalId { get; set; }
        public object Context { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public void AppendError(EasyException error) => this.Error = error;
    }
}
