namespace Light.Easy.Domain.Shared.Models
{
    using Light.Easy.Domain.Common.Enums;

    /// <summary>
    /// Einzelverbindungsnachweis
    /// </summary>
    public class Evn
    {
        public EEvnType EvnType { get; set; }

        public EBillingType BillingType { get; set; }

        public ETargetNumber TargetNumberType { get; set; }
    }
}
