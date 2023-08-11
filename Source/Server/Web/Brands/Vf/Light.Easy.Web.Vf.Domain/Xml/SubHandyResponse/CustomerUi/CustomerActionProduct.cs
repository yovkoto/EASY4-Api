namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi
{
    using Light.Easy.Domain.Common.Enums;
    using System.Collections.Generic;
    using System;

    [Serializable]
    public class CustomerActionProduct
    {
        public EBusinessCase bc { get; set; }

        public ECreditDebitType creditDebitType { get; set; }

        public bool hashw { get; set; }

        public string id { get; set; }

        //public List<ActivationProductSubJson> subs { get; set; }
    }
}
