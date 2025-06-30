namespace Light.Easy.Domain.Data
{
    using Light.Easy.Domain.Data.Base;
    using System.ComponentModel.DataAnnotations;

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
