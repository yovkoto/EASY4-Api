namespace Light.Easy.Web.Otelo.Domain.Request
{
    using System.Collections.Generic;
    using System.Net.Http;
    using Light.Easy.Domain.Security;
    using Light.Easy.Web.Otelo.Domain.Model.Legacy;
    using Newtonsoft.Json;

    public class ImeiRegisterRequest : OteloBaseRequest
    {
        public ImeiRegisterRequest(OperationContext context, string url = null)
            : base(context)
        {
            this.IsLegacy = true;
            this.Url = (url == null ? string.Empty : url) + "imei-later-registration";
            this.Method = HttpMethod.Post;
            this.Model = new ImeiRegistration()
            {
                ImeiRegistrations = context.Model as List<ImeiRegister>
            };
        }

        public class ImeiRegistration
        {
            [JsonProperty("imei_registrations")]
            public List<ImeiRegister> ImeiRegistrations { get; set; }
        }
    }
}
