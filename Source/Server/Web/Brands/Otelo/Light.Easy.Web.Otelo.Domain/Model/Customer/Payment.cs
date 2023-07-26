namespace Light.Easy.Web.Otelo.Domain.Model.Customer
{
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

        public Easy.Domain.Shared.Models.PaymentDTO ToDTO()
        {
            Easy.Domain.Shared.Models.PaymentDTO p = new Easy.Domain.Shared.Models.PaymentDTO();

            // todo: tbd
            p.billType = Easy.Domain.Common.Enums.EBillMediumType.PAPER;

            if (this.BankAccount != null)
            {
                p.type = Easy.Domain.Common.Enums.EPaymentType.bank;
                p.owner = this.BankAccount.Owner;
                p.iban = this.BankAccount.Iban;
            }
            else if (this.CreditCard != null)
            {
                p.type = Easy.Domain.Common.Enums.EPaymentType.creditcard;
                p.owner = this.CreditCard.Owner;
                p.provider = this.CreditCard.Provider;
                p.shortenedNumber = this.CreditCard.ShortenedNumber;
            }
            else
            {
                p.type = Easy.Domain.Common.Enums.EPaymentType.cash;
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
