namespace Light.Easy.Web.AM.Domain.Models
{
    using System;
    using Newtonsoft.Json;

    public class SuperUserLoginRequest
    {
        public Guid SessionId { get; set; }

        [JsonProperty("target-voidx")]
        public string Void { get; set; }
    }
}
