namespace Light.Easy.Domain.Data
{
    using System.Collections.Generic;

    public class ProductHardware : BusinesscaseActivationBase
    {
        public int ProductId { get; set; }

        public virtual Product Product { get; set; }

        // if null - the product does not need hardware
        public int? HardwareId { get; set; }

        /// <summary>
        /// Gets or sets CmKey. Used for otelo and cm.export.
        /// </summary>
        public string CmKey { get; set; }

        /// <summary>
        /// Represents the old combine_prod_sub_keys.
        /// </summary>
        public int CombineKeys { get; set; }

        public virtual Hardware Hardware { get; set; }

        public ICollection<OptionMap> OptionMaps { get; set; }
    }
}
