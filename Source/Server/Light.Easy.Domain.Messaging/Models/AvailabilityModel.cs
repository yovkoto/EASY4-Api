namespace Light.Easy.Domain.Messaging.Models
{
    using System;
    using Light.Easy.Domain.Messaging.Responses;
    using Light.Easy.Domain.Shared.Utils.Mongo;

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
