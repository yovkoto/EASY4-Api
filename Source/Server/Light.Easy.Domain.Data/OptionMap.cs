namespace Light.Easy.Domain.Data
{
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Domain.Common.Enums;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("OptionMap", Schema = Brand.Schema)]
    public class OptionMap : BusinesscaseActivationBase
    {
        public int ProductHardwareId { get; set; }

        public virtual ProductHardware ProductHardware { get; set; }

        public int OptionId { get; set; }

        public virtual Option Option { get; set; }

        public bool? Mandatory { get; set; }

        public bool? Available { get; set; }
    }

    public class BusinesscaseActivationBase : BaseEntity<int>
    {
        public int BusinessCaseId { get; set; }

        public int ActivationTypeId { get; set; }

        [NotMapped]
        public EBusinessCase BusinessCase
        {
            get
            {
                return (EBusinessCase)this.BusinessCaseId;
            }
            set
            {
                this.BusinessCaseId = (int)value;
            }
        }

        [NotMapped]
        public EActivationType ActivationType
        {
            get
            {
                return (EActivationType)this.ActivationTypeId;
            }
            set
            {
                this.ActivationTypeId = (int)value;
            }
        }
    }
}
