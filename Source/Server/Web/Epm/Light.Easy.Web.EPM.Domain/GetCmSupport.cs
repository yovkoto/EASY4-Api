namespace Light.Easy.Web.EPM.Domain
{
    using System.Collections.Generic;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;

    public class GetCmSupport : BaseModelContext<object>, IContainsError
    {
        public List<OteloCmSupport> Otelo { get; set; }

        public dynamic Vf { get; set; }

        public dynamic Dsl { get; set; }

        public List<CableCmSupport> Cable { get; set; }
    }
}
