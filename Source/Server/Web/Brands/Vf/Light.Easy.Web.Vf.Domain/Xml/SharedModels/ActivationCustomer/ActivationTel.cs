namespace Light.Easy.Web.Vf.Domain.Xml.SharedModels.ActivationCustomer
{
    using Light.Easy.Domain.Common.Enums;
    using System;

    [Serializable]
    public class ActivationTel
    {

        public string countryCode { get; set; }
        public string prefix { get; set; }
        public string number { get; set; }
        public ETelType telType { get; set; }

        public string ForUI(bool withLeadingZero)
        {
            string s = string.Format("{0}{1}", this.prefix, this.number);

            if (withLeadingZero)
                return s.StartsWith("0") ? s : "0" + s;
            else
                return s;
        }
    }
}
