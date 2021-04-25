namespace Light.Easy.Domain.Shared.Models
{
    using System;
    using Light.Easy.Domain.Common.Enums;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;

    public class CustomerLogin
    {
        /// <summary>
        /// for otelo and vf it is the msisdn
        /// </summary>
        public string Username { get; set; }

        public string Password { get; set; }

        public DateTime? Birthday { get; set; }

        // [JsonConverter(typeof(StringEnumConverter))]
        public ECustomerLoginType Type { get; set; }

        public string CustomerId { get; set; }
    }
}
