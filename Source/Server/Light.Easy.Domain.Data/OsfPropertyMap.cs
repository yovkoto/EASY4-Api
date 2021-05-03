namespace Light.Easy.Domain.Data
{
    using Light.Easy.Domain.Data.Base;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("OsfPropertyMap", Schema = Brand.Schema)]
    public class OsfPropertyMap : BaseEntityCreatedChanged<int>
    {
        public string TargetId { get; set; }

        public int TargetTypeId { get; set; }

        public string SourceId { get; set; }

        public int SourceTypeId { get; set; }

        public int CsType { get; set; }
    }
}
