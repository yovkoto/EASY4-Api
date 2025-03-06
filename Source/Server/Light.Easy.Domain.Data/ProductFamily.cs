namespace Light.Easy.Domain.Data
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.Base;

    public class ProductFamily : BaseEntityName<int>
    {
        public int? Sort { get; set; }

        public int VvlHardware { get; set; }

        /// <summary>
        /// Needed for the FraudLoginProcess. If tarif is Data - no sms is sent, and dealer has to undergo the 2from6 process.
        /// </summary>
        public int TarifTypeId { get; set; }

        public ICollection<Product> Products { get; set; }

        [NotMapped]
        public ETarifType TarifType
        {
            get { return (ETarifType)this.TarifTypeId; } 
            set { this.TarifTypeId = (int)value; }
        }
    }
}
