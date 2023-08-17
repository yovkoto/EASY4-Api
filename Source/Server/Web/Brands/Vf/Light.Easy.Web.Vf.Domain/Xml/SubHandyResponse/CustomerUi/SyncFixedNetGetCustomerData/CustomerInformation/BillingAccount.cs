namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi.SyncFixedNetGetCustomerData.CustomerInformation
{
    using System;

    [Serializable()]
    public class BillingAccount
    {
        public InvoiceDelivery invoiceDelivery { get; set; }

        public PaymentMethod methodOfPayment { get; set; }

        public CreditCard creditCard { get; set; }
    }
}
