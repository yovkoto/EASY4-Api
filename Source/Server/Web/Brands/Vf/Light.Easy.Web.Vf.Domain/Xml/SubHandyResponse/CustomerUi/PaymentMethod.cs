namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi
{
    using System;

    [Serializable()]
    public class PaymentMethod
    {
        public string paymentMethod { get; set; } = "DIRECT_DEBIT";

        public BankAccount bankAccount { get; set; }
    }
}
