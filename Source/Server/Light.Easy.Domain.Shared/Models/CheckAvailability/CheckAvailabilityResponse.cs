namespace Light.Easy.Domain.Shared.Models.CheckAvailability
{
    using Light.Easy.Domain.Common.Enums;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class CheckAvailabilityResponse
    {
        public List<AvailabilityCombinedBrand> Brands { get; set; }

        public Light.Easy.Domain.Shared.Models.Address Address { get; set; }
    }

    public class AvailabilityCombinedBrand
    {
        public string Key { get; set; }

        public Guid Id { get; set; }

        public ERequestStatus Status { get; set; }

        public List<AvailabilityProduct> Products { get; set; }

        /// <summary>
        /// Additional information such as : marketability, avilabilityMessages and so on.
        /// </summary>
        public object AdditionalConfig { get; set; }
    }


    // since refference to other projects is not possible  we cant do  Light.Easy.Cable.Domain.Model.Element this is not possible
    // and code duplication of the same classes is not okay the response will be prepared in each MS and saga will fill in object data
    public class AvailabilityProduct
    {
        public string ProductId { get; set; }

        public object DSLProperties { get; set; }

        public object KabelProperties { get; set; }

        public object TivanoProperties { get; set; }
    }
}
