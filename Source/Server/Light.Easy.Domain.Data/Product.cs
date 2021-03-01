namespace Light.Easy.Domain.Data
{
    using Light.Easy.Domain.Data.Base;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("StoreProduct")]
    public class Product : BaseEntityIdIntNameKey
    {
        [JsonProperty("brandId")]
        public int BrandId { get; set; }

        [JsonProperty("brand")]
        public virtual Brand Brand { get; set; }

        [JsonProperty("productHardware")]
        public ICollection<ProductHardware> ProductHardware { get; set; }

        [JsonIgnore]
        public int? ActivationFee { get; set; }

        //[NotMapped]
        //public Fee ActivationPrice // TODO FIX is missing
        //{
        //    get
        //    {
        //        return new Fee(this.ActivationFee ?? 0);
        //    }
        //    set
        //    {
        //        this.ActivationFee = value.Price;
        //    }
        //}
    }
}
