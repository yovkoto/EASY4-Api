namespace Light.Easy.Web.Vf.Domain.Xml.SharedModels.ActivationCustomer
{
    using Light.Easy.Web.Vf.Domain.Xml.SharedModels.Constants;
    using System;

    [Serializable]
    public class VFfnPortingModel
    {
        public EPortingTimeType portingDateType { get; set; }
        public DateTime portingDate { get; set; }
        public ENumberPortingType portingNumberType { get; set; }
        public string portingNumbers { get; set; }
        public string howManyNumbersArePorted { get; set; }
        public string providerKey { get; set; }
        public EActionOwnerType sameOrDifferentOwner { get; set; }
        public string ownerFirstname { get; set; }
        public string ownerLastName { get; set; }
        public CustomerAddress address { get; set; }
    }
}
