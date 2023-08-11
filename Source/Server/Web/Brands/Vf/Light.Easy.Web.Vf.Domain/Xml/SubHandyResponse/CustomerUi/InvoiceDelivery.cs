namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi
{
    using System;

    [Serializable()]
    public class InvoiceDelivery
    {
        public string invoiceDeliveryType { get; set; } = "WEBBILL";

        public string itemizedBill { get; set; } = "no";
    }
}
