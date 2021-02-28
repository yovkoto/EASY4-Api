namespace Light.Easy.Domain.Shared.Models
{
    using Light.Easy.Domain.Common.Enums;

    public class Payment
    {
        public EPaymentType type { get; set; }

        public string iban { get; set; }

        public string owner { get; set; }
    }
}
