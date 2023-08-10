namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse
{
    using System.ComponentModel.DataAnnotations.Schema;

    public class ActivationName : DbRawBaseModelId
    {
        [Column("name")]
        public string Name { get; set; }
    }
}
