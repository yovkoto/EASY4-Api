using Light.Easy.Core.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using System.Text.Json.Serialization;

namespace Light.Easy.Store.Domain
{
    [Table("StoreProduct")]
    public class Product : BaseEntityIdIntNameKey
    {
        public int brandId { get; set; }
        public virtual Brand brand { get; set; }
        public ICollection<ProductHardware> productHardware { get; set; }

        [JsonIgnore]
        public int? activationFee { get; set; }

        [NotMapped]
        public Fee activationPrice {
            get {
                return new Fee(this.activationFee ?? 0);
            } 
            set {
                this.activationFee = value.price;
            } 
        }
    }
}
