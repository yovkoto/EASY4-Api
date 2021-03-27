namespace Light.Easy.Domain.Data
{
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Domain.Common.Enums;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("OptionMap", Schema = Brand.Schema)]
    public class OptionMap : BusinesscaseActivationBase
    {
        public int productHardwareId { get; set; }

        public virtual ProductHardware productHardware { get; set; }

        public int optionId { get; set; }

        public virtual Option option { get; set; }

        public bool? mandatory { get; set; }

        public bool? available { get; set; }
    }

    public class BusinesscaseActivationBase : BaseEntity<int>
    {
        public int businessCaseId { get; set; }

        public int activationTypeId { get; set; }

        [NotMapped]
        public EBusinessCase BusinessCase
        {
            get
            {
                return (EBusinessCase)this.businessCaseId;
            }
            set
            {
                this.businessCaseId = (int)value;
            }
        }

        [NotMapped]
        public EActivationType ActivationType
        {
            get
            {
                return (EActivationType)this.activationTypeId;
            }
            set
            {
                this.activationTypeId = (int)value;
            }
        }
    }
}
