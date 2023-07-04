namespace Light.Easy.Gateway.Api.sys.defcon.Models
{
    using System;
    using System.Collections.Generic;
    using System.Runtime.Serialization;

    [Serializable]
    public class DefCon
    {
        public bool BookingAllowed { get; set; }
        public string Notification { get; set; }
        public int State { get; set; }
        public List<string> VoidAllowed { get; set; }
        public bool ContinueActivationWithoutContractsummary { get; set; }
        public List<DefConBrand> Brands { get; set; }
    }
}
