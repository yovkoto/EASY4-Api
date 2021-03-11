namespace Light.Easy.Domain.Data
{
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Domain.Shared.Models;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Product", Schema = Brand.Schema)]
    public class Product : BaseEntityNameKey<int>
    {
        public string osfKey { get; set; }

        public int brandId { get; set; }

        public virtual Brand brand { get; set; }

        public ICollection<ProductHardware> productHardware { get; set; }

        [JsonIgnore]
        public int? ActivationFee { get; set; }

        [NotMapped]
        public Fee ActivationPrice
        {
            get
            {
                return new Fee(this.ActivationFee ?? 0);
            }
            set
            {
                this.ActivationFee = value.price;
            }
        }
    }
}
