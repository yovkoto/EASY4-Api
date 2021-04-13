namespace Light.Easy.Web.Otelo.Domain.Model.Customer
{
    using Light.Easy.Domain.Data.DTO;
    using Newtonsoft.Json;

    public class TopupSingle : TopupSingleDTO
    {
        [JsonProperty("topup_amount")]
        public int updateAmount { get; set; }
    }
}
