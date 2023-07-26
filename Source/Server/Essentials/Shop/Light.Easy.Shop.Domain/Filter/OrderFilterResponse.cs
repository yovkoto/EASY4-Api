namespace Light.Easy.Shop.Domain.Filter
{
    using System.Collections.Generic;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Shop.Domain.DTO;
    using Newtonsoft.Json;

    public class OrderFilterResponse : FilterResponse
    {
        [JsonIgnore]
        public IList<OrderFit> TempSet { get; set; }

        public List<ShopOrderDTO> Orders { get; set; }
    }
}
