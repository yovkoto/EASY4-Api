namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi.Constants;
    using System;
    using System.Collections.Generic;

    [Serializable]
    public class CustomerNba
    {
        public int nbaId { get; set; }

        public string product { get; set; }

        public string sub { get; set; }

        public int at { get; set; }

        public List<string> services { get; set; }

        public string title { get; set; }

        public string uiHint { get; set; }

        public EBusinessCase bc { get; set; }

        public ENbaCategory category { get; set; }
    }
}
