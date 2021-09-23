namespace Light.Easy.Domain.Data
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.Base;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Product", Schema = Brand.Schema)]
    public class Product : BaseEntityNameKey<int>
    {
        public string OsfKey { get; set; }

        public int BrandId { get; set; }

        //public int businessCases { get; set; }

        public int CreditDebitType { get; set; }

        public virtual Brand Brand { get; set; }
        public int FamilyId { get; set; }

        public virtual ProductFamily Family { get; set; }

        /// <summary>
        /// demo filed for bulk operations
        /// </summary>
        //[Column("demo_field")]
        //public string Demo { get; set; }

        //public DateTime Changed { get; set; }

        public ICollection<ProductHardware> ProductHardware { get; set; }

        public ICollection<ProductProperty> Properties { get; set; }

        [JsonIgnore]
        [NotMapped]
        public ECreditDebitType CreditDebit {
            get { return (ECreditDebitType)this.CreditDebitType; }
            set { this.CreditDebitType = (int)value; }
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
