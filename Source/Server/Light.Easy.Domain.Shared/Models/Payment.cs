namespace Light.Easy.Domain.Shared.Models
{
    using Light.Easy.Domain.Common.Enums;

    public class Payment
    {
        public EPaymentType PaymentType { get; set; }

        public string Iban { get; set; }

        public string Owner { get; set; }
    }
}
