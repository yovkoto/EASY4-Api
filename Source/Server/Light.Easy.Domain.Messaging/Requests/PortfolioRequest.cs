namespace Light.Easy.Domain.Messaging.Requests
{
    using System;
    using System.Collections.Generic;
    using Light.Easy.Domain.Messaging.Models;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Web.EPM.Domain;
    using MassTransit;
    using Newtonsoft.Json;
    using static Light.Easy.Domain.Common.Constants;

    public class PortfolioRequest : BusOperationBase, IHasReaction
    {
        public PortfolioRequest() { }

        public PortfolioRequest(IEnumerable<string> brands)
            : this()
        {
            this.Brands = brands;
        }

        public static string[] AllBrands { get { return new string[] { BrandKeys.Vodafone, BrandKeys.Otelo, BrandKeys.Dsl, BrandKeys.Cable, BrandKeys.Tivano }; } }

        public OperationReaction Reaction { get; set; }

        /// <summary>
        /// The brands which will be asced for check.
        /// </summary>
        public IEnumerable<string> Brands { get; set; }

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
