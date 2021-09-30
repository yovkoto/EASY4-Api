namespace Light.Easy.Cable.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Cable.Domain.Model;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class MarketabilityResponse : CableBaseResponse, IApiResponse<Marketability>
    {
        Marketability IApiResponse<Marketability>.Data { get; set; }
    }
}
