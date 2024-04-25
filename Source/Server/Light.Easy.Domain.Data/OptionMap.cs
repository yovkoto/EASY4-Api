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
            get => (EBusinessCase)this.BusinessCaseId;
            set => BusinessCaseId = (int)value;
        }

        public EActivationType ActivationType
        {
            get => (EActivationType)ActivationTypeId;
            set => ActivationTypeId = (int)value;
        }

        public int ConfigTypeId { get; set; }

        public EConfigType ConfigType
        {
            get => (EConfigType)ConfigTypeId;
            set => ConfigTypeId = (int)value;
        }
    }
}
