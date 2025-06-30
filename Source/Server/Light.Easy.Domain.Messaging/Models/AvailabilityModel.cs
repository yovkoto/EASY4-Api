namespace Light.Easy.Domain.Messaging.Models
{
    using Light.Easy.Domain.Messaging.Responses;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using System;

    public class AvailabilityModel
    {
        public Guid Id { get; set; }

        public string Raw { get; set; }

        public AvailabilityBrand Avl { get; set; }
    }

    public class Availability : MongoBase
    {
    }
}
