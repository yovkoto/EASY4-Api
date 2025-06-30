namespace Light.Easy.Domain.Messaging.Requests
{
    using Light.Easy.Domain.Messaging.Models;
    using Light.Easy.Domain.Shared.Models;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;

    public class AvailabilityRequest : BusOperationBase
    {
        public Address Address { get; set; }

        /// <summary>
        /// The brands which will be asced for check.
        /// </summary>
        public List<string> Brands { get; set; }
    }

    public class AvailabilityRequestHook : AvailabilityRequest
    {
        public static AvailabilityRequestHook FromParent(AvailabilityRequest parent, Guid? correlationId)
        {
            var data = JsonConvert.DeserializeObject<AvailabilityRequestHook>(JsonConvert.SerializeObject(parent));

            data.CorrelationId = correlationId ?? Guid.Empty;

            return data;
        }
    }
}
