namespace Light.Easy.Web.Otelo.Domain.Model.Customer
{
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Web.Otelo.Domain.Model.Base;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;

    public class Payment
    {
        [JsonProperty("credit_card")]
        public CreditCard CreditCard { get; set; }

        [JsonProperty("bank_account")]
        public Bank BankAccount { get; set; }

        [JsonProperty("prefered_payment_type")]
        [JsonConverter(typeof(StringEnumConverter))]
        public EOteloPaymentType Type { get; set; }

        public PaymentDTO ToDTO()
        {
            PaymentDTO p = new PaymentDTO();

            // todo: tbd
            p.BillType = Easy.Domain.Common.Enums.EBillMediumType.PAPER;

            if (this.BankAccount != null)
            {
                p.Type = Easy.Domain.Common.Enums.EPaymentType.bank;
                p.Owner = this.BankAccount.Owner;
                p.Iban = this.BankAccount.Iban;
            }
            else if (this.CreditCard != null)
            {
                p.Type = Easy.Domain.Common.Enums.EPaymentType.creditcard;
                p.Owner = this.CreditCard.Owner;
                p.Provider = this.CreditCard.Provider;
                p.ShortenedNumber = this.CreditCard.ShortenedNumber;
            }
            else
            {
                p.Type = Easy.Domain.Common.Enums.EPaymentType.cash;
            }

            return p;
        }
    }

    public class PaymentBase
    {
        public string Owner { get; set; }

        public string Provider { get; set; }
    }

    public class CreditCard : PaymentBase
    {
        [JsonProperty("registration_id")]
        public string RegistrationId { get; set; }

        [JsonProperty("expiration_date")]
        public string ExpirtationDate { get; set; }

        [JsonProperty("shortened_credit_card_number")]
        public string ShortenedNumber { get; set; }
    }

    public class Bank : PaymentBase
    {
        public string Iban { get; set; }
    }
}
