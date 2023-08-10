namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse
{
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("epm_act_productfamily")]
    public class StructProductFamily : ActivationName
    {
        [Column("sort")]
        public int Sort { get; set; }

        [Column("vvl_vfhardware")]
        public bool vvlVFHardwareAllowed { get; set; }
    }
}
