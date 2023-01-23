namespace Light.Easy.Cable.Domain.Response
{
    using Light.Easy.Domain.Shared.Models;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class AvailabilityResponse
    {
        public string addressId { get; set; }
        public Address address { get; set; }
        public List<Light.Easy.Cable.Domain.Model.Element> products { get; set; }
        public string hint { get; set; }
        public bool buvAddress { get; set; }
        public MarketablityResponseRaw marketability { get; set; }
    }
}
