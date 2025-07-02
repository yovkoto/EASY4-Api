namespace Light.Easy.Web.Otelo.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Newtonsoft.Json;
    using System.Collections.Generic;

    public class AuthOptionsResponse : OteloBaseResponse, IApiResponse<GrandTypes>
    {
        public new GrandTypes Data { get; set; }
    }

    public class GrandTypes : BaseModelContext<object>, IContainsError
    {
        [JsonProperty("allowed_grand_types")]
        public List<string> AllowedGrandTypes { get; set; }

        [JsonProperty("denied_grand_types")]
        public List<string> DeniedGrandTypes { get; set; }
    }
}
