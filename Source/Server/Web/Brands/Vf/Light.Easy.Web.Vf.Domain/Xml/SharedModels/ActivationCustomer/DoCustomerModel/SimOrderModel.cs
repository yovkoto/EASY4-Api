namespace Light.Easy.Web.Vf.Domain.Xml.SharedModels.ActivationCustomer.DoCustomerModel
{
    using Light.Easy.Web.Vf.Domain.Xml.SharedModels.Constants;
    using System;

    [Serializable]
    public class SimOrderModel
    {
        public string sim { get; set; }
        public ESimActivatedBy activated { get; set; }
    }
}
