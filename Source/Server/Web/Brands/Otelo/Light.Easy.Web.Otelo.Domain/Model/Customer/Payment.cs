using Light.Easy.Web.Otelo.Domain.Model.Base;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Model.Customer
{
    public class Payment
    {
        [JsonProperty("credit_card")]
        public CreditCard creditCard { get; set; }

        [JsonProperty("bank_account")]
        public Bank bankAccount { get; set; }

        [JsonProperty("prefered_payment_type")]
        [JsonConverter(typeof(StringEnumConverter))]
        public EPaymentType type { get; set; }

        public Easy.Domain.Shared.Models.Payment ToDTO() {
            Easy.Domain.Shared.Models.Payment p = new Easy.Domain.Shared.Models.Payment();

            //todo: tbd
            p.billType = Easy.Domain.Common.Enums.EBillMediumType.PAPER;

            if (this.bankAccount != null)
            {
                p.type = Easy.Domain.Common.Enums.EPaymentType.bank;
                p.owner = this.bankAccount.owner;
                p.iban = this.bankAccount.iban;
            }
            else if (this.creditCard != null)
            {
                p.type = Easy.Domain.Common.Enums.EPaymentType.creditcard;
                p.owner = this.creditCard.owner;
                p.provider = this.creditCard.provider;
                p.shortenedNumber = this.creditCard.shortenedNumber;
            }
            else
            {
                p.type = Easy.Domain.Common.Enums.EPaymentType.cash;
            }

            return p;
        }
    }

    public class PaymentUpdate : Payment
    {
        public string msisdn { get; set; }
    }

    public class PaymentBase
    {
        public string owner { get; set; }

        public string provider { get; set; }
    }

    public class CreditCard : PaymentBase
    {
        [JsonProperty("registration_id")]
        public string registrationId { get; set; }

        [JsonProperty("expiration_date")]
        public string expirtationDate { get; set; }

        [JsonProperty("shortened_credit_card_number")]
        public string shortenedNumber { get; set; }
    }

    public class Bank : PaymentBase
    {
        public string iban { get; set; }
    }
}
