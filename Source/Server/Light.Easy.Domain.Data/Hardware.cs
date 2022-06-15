namespace Light.Easy.Domain.Data
{
    using Light.Easy.Domain.Data.Base;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;

    public class Hardware : BaseEntityNameKeyActive<int>
    {
        public string OsfKey { get; set; }

        public int BrandId { get; set; }

        public virtual Brand Brand { get; set; }

        public int? ActivationFee { get; set; }

        public int? MonthlyFee { get; set; }

        public int? Sort { get; set; }

        /// <summary>
        /// e3 = KeyNecessarry
        /// </summary>
        public int HardwareOptions { get; set; }

        public ICollection<HardwareProperty> Properties { get; set; }

        public override int GetHashCode() => this.Id;
    }
}
