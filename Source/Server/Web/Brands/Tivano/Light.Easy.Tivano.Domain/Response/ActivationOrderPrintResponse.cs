namespace Light.Easy.Tivano.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Error;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class ActivationOrderPrintResponse : TivanoBaseResponse, IApiResponse<ActivationOrderPrintResponseRaw>, IApiAfterApply
    {
        public new ActivationOrderPrintResponseRaw Data { get; set; }
        public void ApplyAfter(IApiRequest request) => throw new NotImplementedException();
    }

    public class ActivationOrderPrintResponseRaw : IContainsError
    {      
        public EasyException Error { get; set; }

        public object Context { get; set; }

        //pdf info in the future declare structure here

        public void AppendError(EasyException error) => this.Error = error;
    }
}
