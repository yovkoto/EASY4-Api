namespace Light.Easy.Gateway.Api.sys.defcon.Models
{
    using Light.Easy.Domain.Common.Models;
    using System.Collections.Generic;

    public class DefCon : ContainsErrorBase
    {
        public bool BookingAllowed { get; set; }

        public string Notification { get; set; }

        public int State { get; set; }

        public List<string> VoidAllowed { get; set; }

        public bool ContinueActivationWithoutContractsummary { get; set; }

        public List<DefConBrand> Brands { get; set; }
    }
}
