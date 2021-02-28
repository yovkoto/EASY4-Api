using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Model.Payment
{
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
        public EPaymentType type { get; set; }

        public string iban { get; set; }
        public string owner { get; set; }
    }
}
