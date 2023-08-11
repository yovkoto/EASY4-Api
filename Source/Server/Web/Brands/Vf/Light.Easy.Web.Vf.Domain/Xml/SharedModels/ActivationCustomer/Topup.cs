namespace Light.Easy.Web.Vf.Domain.Xml.SharedModels.ActivationCustomer
{
    using Light.Easy.Web.Vf.Domain.Xml.SharedModels.Constants;
    using System;

    [Serializable]
    public class Topup
    {
        public int amount { get; set; }
        public int trigger { get; set; }
        public int amountSingle { get; set; }
        public ETopupType type { get; set; }
    }
}
