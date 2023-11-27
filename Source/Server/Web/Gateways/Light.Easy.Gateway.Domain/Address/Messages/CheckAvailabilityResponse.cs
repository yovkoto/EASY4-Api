namespace Light.Easy.Gateway.Domain.Address.Messages
{
    using System;
    using System.Collections.Generic;
    using Light.Easy.Web.Vf.Domain.Xml.SharedModels.Constants;

    public class CheckAvailabilityResponse
    {
        public List<AvailabilityCombinedBrand> Brands { get; set; }

        public Light.Easy.Domain.Shared.Models.Address Address { get; set; }
    }

    public class AvailabilityCombinedBrand
    {
        public string Key { get; set; }

        public Guid Id { get; set; }

        public EActivationRequestStatus Status { get; set; }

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

    // public class DSLproductProperty
    // {
    // public string AreaCode { get; set; }

    // public string Asb { get; set; }

    // public string Bandwidth { get; set; }

    // public string[] ConnectionTypes { get; set; }

    // public bool HasComfort { get; set; }

    // public string OfferedAccessTechnology { get; set; }

    // public int Speed { get; set; }

    // public string SpeedText { get; set; }
    // }
}
