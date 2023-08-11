namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi.SyncFixedNetGetCustomerData.CustomerInformation.Product
{
    using System;

    [Serializable()]
    public class House
    {
        public string details { get; set; }

        public bool ShouldSerializedetails() => !string.IsNullOrEmpty(this.details);
    }
}
