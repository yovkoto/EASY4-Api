namespace Light.Easy.Web.Otelo.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Newtonsoft.Json;
    using static Light.Easy.Web.Otelo.Domain.Response.SendMtanResponse;

    public class SendMtanResponse : OteloBaseResponse, IApiResponse<Mtan>
    {
        public new Mtan Data { get; set; }
    }

    public class Mtan
    {
        [JsonProperty("valid_until")]
        public string ValidUntil { get; set; }
    }
}
