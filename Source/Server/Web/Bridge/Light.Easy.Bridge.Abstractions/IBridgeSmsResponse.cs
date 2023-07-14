namespace Light.Easy.Bridge.Abstractions
{
    using System.Collections.Generic;
    using Light.Easy.Bridge.Domain.Response;

    public interface IBridgeResponse
    {
        List<BridgeSmsResponseModel> Response { get; set; }
    }
}
