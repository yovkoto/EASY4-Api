namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi
{
    using System;

    [Serializable]
    public class BillingAccountStatus
    {
        public string accountNumber { get; set; }
        public bool dunning { get; set; }
        public string dueDate { get; set; }
    }
}
