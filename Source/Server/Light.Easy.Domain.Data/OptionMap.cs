namespace Light.Easy.Domain.Data
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.Base;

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

        public int ConfigTypeId { get; set; }

        public EConfigType ConfigType
        {
            get => (EConfigType)ConfigTypeId;
            set => ConfigTypeId = (int)value;
        }
    }
}
