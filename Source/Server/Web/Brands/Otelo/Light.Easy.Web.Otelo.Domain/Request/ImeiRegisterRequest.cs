namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Web.Otelo.Domain.Model.Legacy;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.Net.Http;

    public class ImeiRegisterRequest : OteloBaseRequest
    {
        public ImeiRegisterRequest(OperationContext context, string url = null)
            : base(context)
        {
            this.IsLegacy = false;
            this.Url = (url == null ? string.Empty : url) + "imei-registration";
            this.Method = HttpMethod.Post;
            this.Model = context.Model as ImeiRegistration;
        }

        public class ImeiRegistration
        {
            [JsonProperty("imei_registrations")]
            public List<ImeiRegister> ImeiRegistrations { get; set; }
        }
    }
}
