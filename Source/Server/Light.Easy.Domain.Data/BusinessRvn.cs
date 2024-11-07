namespace Light.Easy.Domain.Data
{
    using System.ComponentModel.DataAnnotations;
    using Light.Easy.Domain.Data.Base;

    public class BusinessRvn : BaseEntity<int>
    {
        public string RvnId { get; set; }

        public string RvnKey { get; set; }

        [MaxLength(125)]
        public string Name { get; set; }

        public int MinCards { get; set; }

        public bool Visible { get; set; }

        public bool AdditionalOnly { get; set; }

        public string BrandId { get; set; }
    }
}
