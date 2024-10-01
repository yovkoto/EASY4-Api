namespace Light.Easy.Osf.Domain.Lead.Request.App
{
    using System;
    using System.Collections.Generic;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Enums;

    public class CreateLeadAppRequest : CreateLeadBaseRequest, ICreateLeadApp
    {
        public CreateLeadAppRequest()
        {
            this.RequestId = DateTime.Now.ToString(Defaults.UniqueDateTimeDetailed);
        }

        public List<ProductInterest> ProductInterests { get; set; }

        public string Username { get; set; }

        public Guid? ProcessId { get; set; }

        public ELeadSource PortalLeadSource { get; set; }
    }
}
