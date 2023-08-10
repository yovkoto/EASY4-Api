namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse
{
    using System.ComponentModel.DataAnnotations.Schema;

    public class ActivationKeyName : ActivationName
    {
        [Column("l_key")]
        public string Key { get; set; }
    }
}
