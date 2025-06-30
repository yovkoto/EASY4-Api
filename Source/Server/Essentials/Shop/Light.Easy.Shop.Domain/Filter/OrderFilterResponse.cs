namespace Light.Easy.Shop.Domain.Filter
{
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Shop.Domain.DTO;
    using Newtonsoft.Json;
    using System.Collections.Generic;

    public class OrderFilterResponse : FilterResponse
    {
        [JsonIgnore]
        public IList<OrderFit> TempSet { get; set; }

        public List<ShopOrderDTO> Orders { get; set; }
    }
}
