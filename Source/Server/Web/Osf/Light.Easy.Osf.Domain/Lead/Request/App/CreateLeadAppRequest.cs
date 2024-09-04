namespace Light.Easy.Osf.Domain.Lead.Request.App
{
    using System.Collections.Generic;

    public class CreateLeadAppRequest : CreateLeadBaseRequest, ICreateLeadApp
    {
        public List<string> ProductInterests { get; set; }
    }
}
