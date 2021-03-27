namespace Light.Easy.Domain.Data
{
    using Light.Easy.Domain.Data.Base;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("ProductHardware", Schema = Brand.Schema)]
    public class ProductHardware : BusinesscaseActivationBase
    {
        public int productId { get; set; }

        public virtual Product product { get; set; }

        public int hardwareId { get; set; }

        public virtual Hardware hardware { get; set; }

        public ICollection<OptionMap> optionMaps { get; set; }
    }
}
