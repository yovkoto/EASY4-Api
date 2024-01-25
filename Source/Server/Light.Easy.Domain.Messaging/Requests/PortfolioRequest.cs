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

    public class PortfolioRequest : BusOperationBase, IHasReaction, IHasToken
    {
        public PortfolioRequest() { }

        public PortfolioRequest(IEnumerable<string> brands)
            : this()
        {
            this.Brands = brands;
        }

        public static string[] AllBrands { get { return new string[] { BrandKeys.Vodafone, BrandKeys.Otelo, BrandKeys.Dsl, BrandKeys.Cable2, BrandKeys.Tivano }; } }

        public OperationReaction Reaction { get; set; }

        /// <summary>
        /// The brands which will be asced for check.
        /// </summary>
        public IEnumerable<string> Brands { get; set; }
    }

    public class PortfolioRequestHook : BusOperationBase
    {
        /// <summary>
        /// Will contain the base EPM data for the brand.
        /// </summary>
        public BrandEPM Epm { get; set; }

        public static PortfolioRequestHook FromParent(PortfolioRequest parent, BrandEPM epm)
        {
            // todo: (2024-01-24) sm: do with automapper.
            return new PortfolioRequestHook()
            {
                CorrelationId = parent.CorrelationId,
                Epm = epm
            };
        }
    }
}
