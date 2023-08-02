namespace Light.Easy.Domain.Shared.Models
{
    using Light.Easy.Domain.Common.Enums;

    public class PaymentDTO 
    {
        public EPaymentType type { get; set; }

        /// <summary>
        /// used for cable
        /// </summary>
        public EBillMediumType billType { get; set; }

        public string iban { get; set; }

        public string owner { get; set; }

        // for cc
        public string provider { get; set; }

        public string shortenedNumber { get; set; }
    }
}
