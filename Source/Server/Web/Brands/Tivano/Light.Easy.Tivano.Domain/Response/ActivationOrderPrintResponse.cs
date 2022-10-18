namespace Light.Easy.Tivano.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Common.Models;
    using Light.Easy.Domain.Shared.Error;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class ActivationOrderPrintResponse : TivanoBaseResponse, IApiAfterApply, IApiResponse<ActivationOrderPrintResponseRaw>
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
        }
    }

    public class ActivationOrderPrintResponseRaw : IContainsError
    {
        public object Restdata { get; set; }
        public EasyException Error { get; set; }

        public object Context { get; set; }
        //public string Compatibility { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public string Pdf {get;set;}

        public void AppendError(EasyException error) => this.Error = error;
        public object GetData() => throw new NotImplementedException();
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
