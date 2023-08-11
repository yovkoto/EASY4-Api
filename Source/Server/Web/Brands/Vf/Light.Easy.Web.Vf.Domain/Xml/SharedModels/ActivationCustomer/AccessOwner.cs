namespace Light.Easy.Web.Vf.Domain.Xml.SharedModels.ActivationCustomer
{
    using System;

    [Serializable]
    public class AccessOwner
    {
        public Light.Easy.Domain.Common.Enums.ESalutation salutation { get; set; }
        public string firstname { get; set; }
        public string surname { get; set; }
        public DateTime birthday { get; set; }
    }
}
