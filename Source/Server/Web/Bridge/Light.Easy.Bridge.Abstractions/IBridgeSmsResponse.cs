namespace Light.Easy.Bridge.Abstractions
{
    using Light.Easy.Bridge.Domain.Response;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public interface IBridgeSmsResponse
    {
        List<BridgeSmsResponseModel> Response { get; set; }
    }
}
