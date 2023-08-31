namespace Light.Easy.Gateway.Domain.Support.Messages
{
    using System;
    using System.Collections.Generic;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Web.EPM.Domain;

    public class GetBrandsCacheRequest
    {
        public Guid CorrelationId { get; set; }

        // from redis to saga
        //public List<BrandEPM> Brands { get; set; }

        // for individualConsumer
        public BrandDTO Brand { get; set; }

        public string VoId { get; set; }

        //public EasyPrincipal Principal { get; set; }
        public string Token { get; set; }
    }
}
