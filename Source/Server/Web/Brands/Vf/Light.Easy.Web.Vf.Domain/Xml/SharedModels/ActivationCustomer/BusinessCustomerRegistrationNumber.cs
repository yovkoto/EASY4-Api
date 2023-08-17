namespace Light.Easy.Web.Vf.Domain.Xml.SharedModels.ActivationCustomer
{
    using System;

    [Serializable]
    public class BusinessCustomerRegistrationNumber
    {
        public string numberType { get; set; }
        public string number { get; set; }
        public string city { get; set; }
    }
}
