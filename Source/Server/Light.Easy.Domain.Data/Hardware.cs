namespace Light.Easy.Domain.Data
{
    using Light.Easy.Domain.Data.Base;
    using Newtonsoft.Json;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("StoreHArdware")]

    public class Hardware : BaseEntityIdIntNameKey
    {
        public string osfKey { get; set; }

        [JsonProperty("brandId")]
        public int BrandId { get; set; }

        [JsonProperty("brand")]
        public virtual Brand Brand { get; set; }
    }
}
