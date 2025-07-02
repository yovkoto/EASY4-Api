namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public class DbRawBaseModelId
    {
        [Key]
        [Column("l_id")]
        public int Id { get; set; }
    }
}
