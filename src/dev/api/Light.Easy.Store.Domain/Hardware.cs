namespace Light.Easy.Store.Domain
{
    using Light.Easy.Core.Domain;
    using Newtonsoft.Json;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("StoreHArdware")]

    public class Hardware : BaseEntityIdIntNameKey
    {
        [JsonProperty("brandId")]
        public int BrandId { get; set; }

        [JsonProperty("brand")]
        public virtual Brand Brand { get; set; }
    }
}
