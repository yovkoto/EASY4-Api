namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("epm_act_brand")]
    public class ActivationBrand : ActivationKeyName
    {
        [NotMapped]
        public List<ActivationSub> subs { get; set; }

        [Column("sort")]
        public int Sort { get; set; }

        [NotMapped]
        public BrandProps brandProps { get; set; }

        public Brand ForUI()
        {
            return new Brand()
            {
                id = this.Key,
                name = this.Name,
                products = new List<Product>(),
                subs = new List<Sub>(),
                services = new List<Service>()
            };
        }
    }
}
