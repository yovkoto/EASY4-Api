namespace Light.Easy.Domain.Data
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.Base;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Product", Schema = Brand.Schema)]
    public class Product : BaseEntityNameKey<int>
    {
        public string osfKey { get; set; }

        public int brandId { get; set; }

        //public int businessCases { get; set; }

        public int creditDebitType { get; set; }

        public virtual Brand brand { get; set; }
        public int familyId { get; set; }

        public virtual ProductFamily family { get; set; }

        public ICollection<ProductHardware> productHardware { get; set; }

        public ICollection<ProductProperty> properties { get; set; }

        [JsonIgnore]
        [NotMapped]
        public ECreditDebitType CreditDebit {
            get { return (ECreditDebitType)this.creditDebitType; }
            set { this.creditDebitType = (int)value; }
        }

        [JsonIgnore]
        public int? ActivationFee { get; set; }

        //todo: move objects to EPM.Domain
        /*
        [NotMapped]
        public FeeDTO ActivationPrice
        {
            get
            {
                return new FeeDTO(this.ActivationFee ?? 0);
            }
            set
            {
                this.ActivationFee = value.price;
            }
        }
        */
    }
}
