namespace Light.Easy.Domain.Data
{
    using Light.Easy.Domain.Data.Base;
    using Newtonsoft.Json;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Hardware", Schema = Brand.Schema)]

    public class Hardware : BaseEntityNameKey<int>
    {
        public string osfKey { get; set; }

        public int brandId { get; set; }

        public virtual Brand brand { get; set; }
    }
}
