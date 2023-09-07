namespace Light.Easy.Dsl.Domain.Xml
{
    using System;

    [Serializable]
    public class BillingAccount
    {
        public InvoiceDelivery invoiceDelivery { get; set; }

        public PaymentMethod methodOfPayment { get; set; }

        public CreditCard creditCard { get; set; }
    }

    [Serializable]
    public class BillingExistingAccount
    {
        public InvoiceDelivery invoiceDelivery { get; set; }
    }

    [Serializable]
    public class BillingAccountStatus
    {
        public string accountNumber { get; set; }

        public bool dunning { get; set; }

        public string dueDate { get; set; }
    }

    [Serializable]
    public class InvoiceDelivery
    {
        public string invoiceDeliveryType { get; set; } = "WEBBILL";

        public string itemizedBill { get; set; } = "no";
    }

    [Serializable]
    public class PaymentMethod
    {
        public string paymentMethod { get; set; } = "DIRECT_DEBIT";

        public BankAccount bankAccount { get; set; }
    }

    [Serializable]
    public class BankAccount
    {
        public string IBAN { get; set; }

        public string BIC { get; set; }

        public bool isDeviatingOwner { get; set; } = false;

        public string owner { get; set; }

        public Address bankAddress { get; set; }
    }

    [Serializable]
    public class CreditCard
    {
        public string creditCardNumber { get; set; }

        public CreditCardValdiity validUntil { get; set; }

        public string creditInstitution { get; set; }
    }

    [Serializable]
    public class CreditCardValdiity
    {
        public string month { get; set; }

        public string year { get; set; }
    }
}
