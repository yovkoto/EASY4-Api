namespace Light.Easy.Gateway.Api.sys.defcon.Models
{
    using System.Collections.Generic;
    using Light.Easy.Domain.Common.Models;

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
