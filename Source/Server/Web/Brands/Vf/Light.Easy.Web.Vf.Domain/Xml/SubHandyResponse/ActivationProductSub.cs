namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse
{
    using Light.Easy.Domain.Common.Enums;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("epm_act_product_sub")]
    public class ActivationProductSub : DbRawBaseModelId
    {
        [Column("product_id")]
        [ForeignKey("Product")]
        public int ProductId { get; set; }
        public ActivationProduct Product { get; set; }

        [Column("sub_id")]
        [ForeignKey("Sub")]
        public int SubId { get; set; }
        public ActivationSub Sub { get; set; }

        [Column("businesscase_id")]
        public int BusinesCaseId { get; set; }

        [NotMapped]
        public EBusinessCase BusinesCase { get { return (EBusinessCase)this.BusinesCaseId; } set { this.BusinesCaseId = (int)value; } }

        /// <summary>
        /// Act=1, Port=2, (Act&Port=3)
        /// </summary>
        [Column("activationtype_id")]
        public int ActivationTypeId { get; set; }

        [NotMapped]
        public EActivationType ActivationType { get { return (EActivationType)this.ActivationTypeId; } set { this.ActivationTypeId = (int)value; } }

        [Column("ultracard")]
        public int Ultracard { get; set; }

        [Column("combine_prod_sub_keys")]
        public bool? CombineProdSubKeys { get; set; }
    }
}
