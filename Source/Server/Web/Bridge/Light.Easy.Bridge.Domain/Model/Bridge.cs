using Light.Easy.Domain.Common.Interfaces;
using Light.Easy.Domain.Data.DTO.Base;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Light.Easy.Bridge.Domain.Model
{
    public class Bridges : BaseModelContext<string>, IContainsError
    {
        public List<Smes> Smeses { get; set; }
        //public List<Mail> Emails { get; set; }
    }
    public class Smes
    {
        public int Type { get; private set; } = (int)Light.Easy.Domain.Common.Enums.EComType.SMSDirtect;

        public Smes()
        {
        }

        [JsonConstructor]
        public Smes(string msisdn)
        {
            this.Mobile = msisdn;
        }
        public string Subject { get; set; } = "Subject";
        public string Mobile { get; set; }
        public string Sender { get; set; }
        public string Body { get; set; }
    }

    //public class Mail
    //{
    //    public int Type { get; set; }
    //    public string Email { get; set; }
    //    public string Body { get; set; }
    //}

}
