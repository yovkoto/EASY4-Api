namespace Light.Easy.Domain.Data
{
    using Light.Easy.Domain.Data.Base;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("StoreProductHardware")]
    public class ProductHardware : BaseEntity<int>
    {
        [JsonProperty("productId")]
        public int ProductId { get; set; }

        [JsonProperty("product")]
        public virtual Product Product { get; set; }

        [JsonProperty("hardwareId")]
        public int HardwareId { get; set; }

        [JsonProperty("hardware")]
        public virtual Hardware Hardware { get; set; }

        [JsonProperty("optionMaps")]
        public ICollection<OptionMap> OptionMaps { get; set; }
    }
}
