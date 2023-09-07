namespace Light.Easy.Dsl.Domain.Xml
{
    using System;

    [Serializable]
    public class Availability
    {
        public string orderId { get; set; }

        public string voId { get; set; }

        public AvailabilityAddress dslCustomerAddress { get; set; }
    }

    [Serializable]
    public class AvailabilityAddress
    {
        public string postcode { get; set; }

        public string city { get; set; }

        public string street { get; set; }

        public string housenumber { get; set; }
    }
}
