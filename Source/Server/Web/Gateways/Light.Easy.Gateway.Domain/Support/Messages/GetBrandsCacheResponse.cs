namespace Light.Easy.Gateway.Domain.Support.Messages
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Web.EPM.Domain;

    public class GetBrandsCacheResponse : BaseModelContext<string>, IContainsError
    {
        public List<BrandEPM> Brands { get; set; }

        public BrandEPM Brand { get; set; }
    }

    public interface IGetBrandsCacheResponse
    {
        public int Index { get; set; }

        public Guid CorrelationId { get; set; }

        public GetBrandsCacheResponse ResponseBrandsCacheFromService { get; set; }
    }
}
