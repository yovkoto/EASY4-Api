namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi.SyncFixedNetGetCustomerData.CustomerInformation.Product
{
    using System;

    [Serializable()]
    public class AppartmentHouse : House
    {
        public string entranceLocation { get; set; }
        public string appartmentLocation { get; set; }
        public string floor { get; set; }
    }
}
