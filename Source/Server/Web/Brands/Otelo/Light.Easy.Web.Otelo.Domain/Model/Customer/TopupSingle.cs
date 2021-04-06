namespace Light.Easy.Web.Otelo.Domain.Model.Customer
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.DTO;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;
    using System.Collections.Generic;

    public class TopupSingle : TopupSingleDTO
    {
        [JsonProperty("topup_amount")]
        public int updateAmount { get; set; }
    }
}
