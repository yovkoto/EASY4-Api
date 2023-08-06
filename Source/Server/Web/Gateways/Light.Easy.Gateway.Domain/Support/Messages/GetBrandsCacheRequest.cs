namespace Light.Easy.Gateway.Domain.Support.Messages
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using Light.Easy.Web.EPM.Domain;

    public class GetBrandsCacheRequest
    {
        public Guid CorrelationId { get; set; }

        // from redis to saga
        public List<BrandEPM> Brands { get; set; }

        // for individualConsumer
        public BrandEPM Brand { get; set; }

        public string VoId { get; set; }
    }
}
