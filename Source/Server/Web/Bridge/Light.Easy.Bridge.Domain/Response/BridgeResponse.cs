namespace Light.Easy.Bridge.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;

    public class BridgeResponse : BridgeBaseResponse, IApiResponse<BridgeResponseModel>
    {
        public new BridgeResponseModel Data { get; set; }
    }

    public class BridgeResponseModel : BaseModelContext<string>, IContainsError
    {
    }

    public class BridgeSmsResponseModel
    {
        public bool Error { get; set; }

        public int Status { get; set; }

        public string Text { get; set; }

        public string Recipient { get; set; }
    }

    public class BridgeMailResponseModel : BridgeSmsResponseModel
    {
        public string Email { get; set; }
    }
}
