namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Shared.Models;

    public class PaymentDTO : BaseModelContext<string>, IContainsError
    {
        public EPaymentType Type { get; set; }

        /// <summary>
        /// used for cable
        /// </summary>
        public EBillMediumType BillType { get; set; }

        public string Iban { get; set; }

        public string Owner { get; set; }

        // for cc
        public string Provider { get; set; }

        public string ShortenedNumber { get; set; }
    }
}
