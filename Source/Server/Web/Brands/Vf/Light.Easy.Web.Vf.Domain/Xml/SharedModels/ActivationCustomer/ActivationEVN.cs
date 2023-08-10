namespace Light.Easy.Web.Vf.Domain.Xml.SharedModels.ActivationCustomer
{
    using Light.Easy.Domain.Common.Enums;
    using System;

    [Serializable]
    public class ActivationEVN
    {
        public EBillingType billingType { get; set; }

        public EEvnType evnType { get; set; }

        public ETargetNumber targetNumberType { get; set; }
    }
}
