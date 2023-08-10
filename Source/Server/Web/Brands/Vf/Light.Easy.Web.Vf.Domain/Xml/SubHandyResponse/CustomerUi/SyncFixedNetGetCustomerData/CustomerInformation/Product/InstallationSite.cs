namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi.SyncFixedNetGetCustomerData.CustomerInformation.Product
{
    using Light.Easy.Web.Vf.Domain.Xml.SharedModels.ActivationCustomer;
    using System;

    [Serializable()]
    public class InstallationSite
    {
        public Address address { get; set; }

        public House detachedHouse { get; set; }

        public AppartmentHouse appartmentHouse { get; set; }

        public DeviantOwner accessOwner { get; set; }

        public AccessOwner previousAccessOwner { get; set; }

        public AccessNumber previousAccessNumber { get; set; }

        public bool moveWithPorting { get; set; }
    }
}
