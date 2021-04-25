namespace Light.Easy.Domain.Data
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("ProductHardware", Schema = Brand.Schema)]
    public class ProductHardware : BusinesscaseActivationBase
    {
        public int ProductId { get; set; }

        public virtual Product Product { get; set; }

        // if null - the product does not need hardware
        public int? HardwareId { get; set; }

        public virtual Hardware Hardware { get; set; }

        public ICollection<OptionMap> OptionMaps { get; set; }
    }
}
