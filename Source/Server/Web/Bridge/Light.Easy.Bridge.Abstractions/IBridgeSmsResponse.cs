namespace Light.Easy.Bridge.Abstractions
{
    using Light.Easy.Bridge.Domain.Response;
    using System.Collections.Generic;

    public interface IBridgeResponse
    {
        List<BridgeSmsResponseModel> Response { get; set; }
    }
}
