namespace Light.Easy.Gateway.Domain.Email
{
    using System.Collections.Generic;
    using Light.Easy.Domain.Common.Enums;

    public class SendEmailRequest
    {
        public EEmailType EmailType { get; set; }

        public Dictionary<string, string> Properties { get; set; }

        public string To { get; set; }
    }
}
