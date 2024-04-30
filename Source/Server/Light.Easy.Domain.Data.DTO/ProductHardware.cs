namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Common.Enums;

    public class ProductHardwareOption
    {
        public string Brand { get; set; }

        public string ProductKey { get; set; }

        public string HardwareKey { get; set; }

        public string OptionKey { get; set; }

        public string ProductOsfKey { get; set; }

        public string HardwareOsfKey { get; set; }

        public string OptionOsfKey { get; set; }

        public EBusinessCase BusinessCase { get; set; }

        public EActivationType ActivationType { get; set; }

        public bool? Mandatory { get; set; }

        public EServiceType ServiceType { get; set; }

        public EConfigTypeProductSubService ConfigType { get; set; } 
    }
}
