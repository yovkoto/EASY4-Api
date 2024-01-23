namespace Light.Easy.Domain.Messaging.Requests
{
    using System;
    using System.Collections.Generic;
    using Light.Easy.Domain.Messaging.Models;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Web.EPM.Domain;
    using MassTransit;
    using Newtonsoft.Json;

    public class PortfolioRequest : BusOperationBase
    {
        /// <summary>
        /// The brands which will be asced for check.
        /// </summary>
        public List<string> Brands { get; set; }

        /// <summary>
        /// Will contain the base EPM data for the brand.
        /// </summary>
        public BrandEPM Epm { get; set; }
    }

    public class PortfolioRequestHook : PortfolioRequest
    {
        public static PortfolioRequestHook FromParent(PortfolioRequest parent, Guid? correlationId)
        {
            var data = JsonConvert.DeserializeObject<PortfolioRequestHook>(JsonConvert.SerializeObject(parent));

            data.CorrelationId = correlationId ?? Guid.Empty;

            return data;
        }
    }
}
