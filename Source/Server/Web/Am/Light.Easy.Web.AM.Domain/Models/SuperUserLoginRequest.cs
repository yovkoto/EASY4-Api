namespace Light.Easy.Web.AM.Domain.Models
{
    using Newtonsoft.Json;
    using System;

    public class SuperUserLoginRequest
    {
        public Guid SessionId { get; set; }

        [JsonProperty("target-voidx")]
        public string Void { get; set; }
    }
}
