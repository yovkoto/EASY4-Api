namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi.Constants;
    using System;
    using System.Collections.Generic;

    [Serializable]
    public class CustomerAction : CustomerNba
    {
        public string name { get; set; }

        public bool active { get; set; }

        public ECustomerActionType type { get; set; }

        public ECustomerActionPurchase purchase { get; set; }

        public DateTime possibleFrom { get; set; }

        public EBusinessCase bc { get; set; }

        public EActivationType at { get; set; }

        public List<CustomerActionProduct> products { get; set; }
    }
}
