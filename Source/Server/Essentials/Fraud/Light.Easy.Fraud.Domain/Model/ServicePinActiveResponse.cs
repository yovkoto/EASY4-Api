namespace Light.Easy.Osf.Domain.ServicePin
{
    using Light.Easy.Domain.Common.Models;
    using Microsoft.AspNetCore.Mvc.ApiExplorer;

    public class ServicePinActiveResponse : ContainsErrorBase
    {
        public string Status { get; set; }

        public bool Ok { get { return this.Status == "active"; } }
    }
}
