namespace Light.Easy.Domain.Data
{
    using Light.Easy.Domain.Data.Base;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("StoreBrand")]
    public class Brand : BaseEntityIdIntNameKey
    {
        [JsonProperty("products")]
        public ICollection<Product> Products { get; set; }

        [JsonProperty("options")]
        public ICollection<Option> Options { get; set; }

        [JsonProperty("hardware")]
        public ICollection<Hardware> Hardware { get; set; }
<<<<<<< HEAD
=======
        //public ICollection<ProductHardware> productsWithHardware { get; set; }
>>>>>>> sample-saga
    }
}
