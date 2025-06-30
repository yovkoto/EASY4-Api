namespace Light.Easy.Gateway.Domain.Email
{
    using Light.Easy.Domain.Common.Enums;
    using System.Collections.Generic;

    public class SendEmailRequest
    {
        public EEmailType EmailType { get; set; }

        public Dictionary<string, dynamic> Properties { get; set; }

        //public List<Dictionary<string, string>> LoopObjects { get; set; }

        public string To { get; set; }
    }
}
