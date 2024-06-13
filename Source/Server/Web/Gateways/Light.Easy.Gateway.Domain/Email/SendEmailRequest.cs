namespace Light.Easy.Gateway.Domain.Email
{
    using System.Collections.Generic;
    using Light.Easy.Domain.Common.Enums;

    public class SendEmailRequest
    {
        public EEmailType EmailType { get; set; }

        public Dictionary<string, dynamic> Properties { get; set; }

        //public List<Dictionary<string, string>> LoopObjects { get; set; }

        public string To { get; set; }
    }
}
