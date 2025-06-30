namespace Light.Easy.Web.Otelo.Domain.Model.Booking
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Web.Otelo.Domain.Model.Store;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;
    using System.Collections.Generic;

    public class PreactiveCard : BaseModelContext<string>, IContainsError
    {
        [JsonProperty("contract_id")]
        public long ContractId { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public EMarket Market { get; set; }

        [JsonProperty("preactivated_tariff")]
        public Product PreactivatedTariff { get; set; }

        [JsonProperty("activatable_tariffs")]
        public List<Product> ActivatableTariffs { get; set; }
    }
}
