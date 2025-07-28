namespace Light.Easy.Domain.Data
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.Base;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;

    public class Product : BaseEntityNameKeyActive<int>
    {
        public string OsfKey { get; set; }

        public int BrandId { get; set; }

        // public int businessCases { get; set; }
        public int CreditDebitType { get; set; }

        public int FamilyId { get; set; }

        public int CategoryId { get; set; }

        public int Sort { get; set; }

        public string Validity { get; set; }

        /// <summary>
        /// used in UI to do additional filtering e.g. SortFocus = 0 not shown
        /// </summary>
        public int? SortFocus { get; set; }

        public virtual ProductFamily Family { get; set; }

        public virtual ProductCategory Category { get; set; }

        public virtual Brand Brand { get; set; }

        /// <summary>
        /// demo filed for bulk operations
        /// </summary>
        // public string Demo { get; set; }
        public DateTime Changed { get; set; }

        public ICollection<ProductHardware> ProductHardware { get; set; }

        public ICollection<ProductProperty> Properties { get; set; }

        [JsonIgnore]
        public ECreditDebitType CreditDebit
        {
            get { return (ECreditDebitType)this.CreditDebitType; }
            set { this.CreditDebitType = (int)value; }
        }

        [JsonIgnore]
        public ECustomerType CustomerType
        {
            get { return (ECustomerType)this.CustomerTypeId; }
            set { this.CustomerTypeId = (int)value; }
        }

        [JsonIgnore]
        public int? ActivationFee { get; set; }

        public int? MonthlyFee { get; set; }

        public int ActivationTypeId { get; set; }

        public string AgeValidation { get; set; }

        public int CustomerTypeId { get; set; }

        public override int GetHashCode() => this.Id;

        public override bool Equals(object obj)
        {
            if (obj is Product product)
            {
                return this.Id == product.Id;
            }

            return false;
        }
    }
}
