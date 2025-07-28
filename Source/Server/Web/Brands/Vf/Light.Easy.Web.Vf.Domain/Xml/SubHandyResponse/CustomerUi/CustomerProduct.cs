namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi
{
    using Light.Easy.Domain.Common.Enums;
    using System;
    using System.Collections.Generic;

    [Serializable]
    public class CustomerProduct
    {
        public string id { get; set; }

        public string name { get; set; }

        public List<string> services { get; set; }

        public object servicesFull { get; set; }

        public ECreditDebitType creditDebitType { get; set; }

        public string sub { get; set; }

        //public List<ActivationProductSubJson> subs { get; set; }

        public List<int> processes { get; set; }

        public string serialNumber { get; set; }

        public int minimumContractDuration { get; set; }

        public string voice_ProductOfferingOccurrence { get; set; }

        public string internetFlat_ProductOfferingOccurrence { get; set; }

        public string hardware_ProductOfferingOccurrence { get; set; }

        public string security_ProductOfferingOccurrence { get; set; }

        public bool? masteredInAO { get; set; }

        public string lineType { get; set; }
    }
}
