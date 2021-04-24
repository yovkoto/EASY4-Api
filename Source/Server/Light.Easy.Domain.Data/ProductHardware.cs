namespace Light.Easy.Domain.Data
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("ProductHardware", Schema = Brand.Schema)]
    public class ProductHardware : BusinesscaseActivationBase
    {
        public int productId { get; set; }

        public virtual Product product { get; set; }

        // if null - the product does not need hardware
        public int? hardwareId { get; set; }

        public virtual Hardware hardware { get; set; }

        public ICollection<OptionMap> optionMaps { get; set; }
    }
}
