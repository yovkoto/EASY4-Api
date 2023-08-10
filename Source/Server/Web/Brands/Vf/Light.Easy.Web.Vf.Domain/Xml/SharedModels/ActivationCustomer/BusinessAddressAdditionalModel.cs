namespace Light.Easy.Web.Vf.Domain.Xml.SharedModels.ActivationCustomer
{
    using Light.Easy.Domain.Shared.Models;
    using System;

    [Serializable]
    public class BusinessAddressAdditionalModel
    {
        public string firmaSalutation { get; set; }
        public string firmName { get; set; }
        public string firmNameAdditional { get; set; }
        public string partnerName { get; set; }
        public string landcode { get; set; }
        public Tel tel { get; set; }
    }
}
