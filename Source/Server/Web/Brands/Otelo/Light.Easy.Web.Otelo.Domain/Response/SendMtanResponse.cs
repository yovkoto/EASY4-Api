namespace Light.Easy.Web.Otelo.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Newtonsoft.Json;

    public class SendMtanResponse : OteloBaseResponse, IApiResponse<Mtan>
    {
        public new Mtan Data { get; set; }
    }

    public class Mtan : BaseModelContext<object>, IContainsError
    {
        [JsonProperty("valid_until")]
        public string ValidUntil { get; set; }
    }
}
