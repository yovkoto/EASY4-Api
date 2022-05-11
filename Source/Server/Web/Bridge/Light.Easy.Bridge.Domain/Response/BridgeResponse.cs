namespace Light.Easy.Bridge.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Bridge.Domain.Model;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using System;
    using System.Collections.Generic;
    using System.Text;
    public class BridgeResponse : BridgeBaseResponse, IApiResponse<BridgeResponseModel>
    {
        public new BridgeResponseModel Data { get; set; }
    }

    public class BridgeResponseModel : BaseModelContext<string>, IContainsError
    {

    }
    public class BridgeClientResponseModel
    {
        public bool Error { get; set; }
        public int Status { get; set; }
        public string Text { get; set; }
        public string Msisdn { get; set; }
    }
}
