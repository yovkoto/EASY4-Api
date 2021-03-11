using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Model.Base
{
    public enum EPaymentModel
    {
        PREPAID, POSTPAID
    }

    public enum EPaymentType
    {
        PayPal, 
        CreditCard, 
        BankAccount, 
        OnAccount, 
        OnAccountWithPrepayment, 
        PrePayment
    }

    public class Payment
    {
        [JsonConverter(typeof(StringEnumConverter))]
        public EPaymentType type { get; set; }

        public string iban { get; set; }
        public string owner { get; set; }
    }
}
