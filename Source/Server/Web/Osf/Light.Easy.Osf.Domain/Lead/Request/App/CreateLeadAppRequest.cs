namespace Light.Easy.Osf.Domain.Lead.Request.App
{
    using System;
    using System.Collections.Generic;
    using Light.Easy.Domain.Common;

    public class CreateLeadAppRequest : CreateLeadBaseRequest, ICreateLeadApp
    {
        public override string RequestId => DateTime.Now.ToString(Defaults.UniqueDateTimeDetailed);

        public List<string> ProductInterests { get; set; }
    }
}
