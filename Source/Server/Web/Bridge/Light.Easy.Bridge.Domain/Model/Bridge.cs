namespace Light.Easy.Bridge.Domain.Model
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class Bridges : BaseModelContext<string>, IContainsError
    {
        public List<object> Messages { get; set; }
    }

    public class BridgeBase
    {
        [Required]
        public string Target { get; set; }

        public string Body { get; set; }

        public Dictionary<string, string> Properties { get; set; }

        public int Type { get; protected set; } = (int)Light.Easy.Domain.Common.Enums.EComType.EMail;
    }

    public class Sms : BridgeBase, IAutoValidate
    {
        public Sms()
        {
            this.Type = (int)Light.Easy.Domain.Common.Enums.EComType.SMSDirtect;
        }

        [JsonConstructor]
        public Sms(string msisdn)
            : this()
        {
            this.Mobile = msisdn;
        }

        public string Mobile
        {
            get { return this.Target; }
            set { this.Target = value; }
        }

        // https://www.quora.com/Why-is-the-maximum-for-SMS-Sender-ID-only-11-characters
        [MaxLength(11)]
        public string Sender { get; set; }
    }

    public class Email : BridgeBase
    {
        public Email()
        {
            this.Type = (int)Light.Easy.Domain.Common.Enums.EComType.EMail;
        }

        public string Recipient
        {
            get { return this.Target; }
            set { this.Target = value; }
        }

        public string Subject { get; set; }

        public string Template { get; set; }
    }

    public class EmailBridge : Email
    {
        public EmailBridge()
        {
            this.Type = this.Template;
        }

        public static EmailBridge CreateInstance(Email data)
        {
            EmailBridge email = new EmailBridge();
            email.Type = data.Template;
            email.Properties = data.Properties;
            email.Recipient = data.Recipient;
            email.Subject = data.Subject;
            email.Target = data.Target;
            email.Body = data.Body;

            return email;
        }

        public new string Type { get; set; }
    }
}
