namespace Light.Easy.Tivano.Domain.Response
{
    using System;
    using System.Collections.Generic;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Common.Models;
    using Light.Easy.Domain.Shared.Error;
    using Newtonsoft.Json;

    public class ActivationOrderPrintResponse : TivanoBrandServiceClientBaseResponse, IApiAfterApply, IApiResponse<ActivationOrderPrintResponseRaw>
    {
        public new ActivationOrderPrintResponseRaw Data { get; set; }
        public void ApplyAfter(IApiRequest request)
        {
            if (this.Result.StatusCode == System.Net.HttpStatusCode.NotAcceptable)
            {
                var api = JsonConvert.DeserializeObject<ActivationOrderValidationError>(this.Result.Raw);
                this.Data = new ActivationOrderPrintResponseRaw();
                this.Data.AppendError(new Easy.Domain.Shared.Error.EasyException("406", api));
            }
            else if (this.Result.StatusCode == System.Net.HttpStatusCode.OK)
            {
                this.Data = new ActivationOrderPrintResponseRaw();
                this.Data.Pdf = this.Result.ResponseAsBytes;
            }
        }
    }

    public class ActivationOrderPrintResponseRaw : IContainsError
    {
        [JsonProperty("orderstatus")]
        public OrderStatus OrderStatus { get; set; }
        public EasyException Error { get; set; }
        public object Context { get; set; }
        public byte[] Pdf { get; set; }
        public string PdfName { get; set; }
        public void AppendError(EasyException error) => this.Error = error;
        public object GetData() => throw new NotImplementedException();
    }

    [Serializable]
    public class OrderStatus
    {
        public string Barcode { get; set; }

        [JsonProperty("externalid")]
        public string ExternalId { get; set; }

        [JsonProperty("orderdate")]
        public DateTime Orderdate { get; set; }

        public List<TivanoOrderStatus> Status { get; set; }
    }

    [Serializable]
    public class TivanoOrderStatus
    {
        public string Code { get; set; }
        public string Description { get; set; }

        [JsonProperty("timestamp")]
        public DateTime Timestamp { get; set; }
    }

    public class ActivationOrderValidationError
    {
        public TivanoApiErrorInner Error { get; set; }
    }

    public class TivanoApiErrorInner
    {
        public string Code { get; set; }
        public List<ApiErrorDetail> Details { get; set; }
        public string Text { get; set; }
    }
}
