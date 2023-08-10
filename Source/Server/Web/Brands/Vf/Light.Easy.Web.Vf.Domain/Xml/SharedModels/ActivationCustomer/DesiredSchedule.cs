namespace Light.Easy.Web.Vf.Domain.Xml.SharedModels.ActivationCustomer
{
    using Light.Easy.Web.Vf.Domain.Xml.SharedModels.Constants;
    using System;

    [Serializable]
    public class DesiredSchedule
    {
        public EDesiredSchedule dateType { get; set; }
        public DateTime date { get; set; }
    };
}
