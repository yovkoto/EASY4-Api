namespace Light.Easy.Domain.Web.Mvc.Models
{
    using Light.Easy.Domain.Common.Utils;
    using Microsoft.AspNetCore.Http;
    using Newtonsoft.Json.Linq;
    using System.Collections.Generic;

    public class ProxyModel
    {
        public string Url { get; set; }

        public string Method { get; set; }

        public string Data { get; set; }

        public NetRequest GetRequest(HttpContext httpContext)
        {
            NetRequest nr = new NetRequest()
            {
                Url = this.Url,
                Method = new System.Net.Http.HttpMethod(this.Method),
                Headers = new Dictionary<string, string>()
            };

            if (nr.Method != System.Net.Http.HttpMethod.Get)
            {
                nr.Data = JObject.Parse(this.Data);
            }

            foreach (var h in httpContext.Request.Headers)
            {
                nr.Headers.Add(h.Key, h.Value);
            }

            return nr;
        }
    }
}
