using Light.Easy.Domain.Common.Interfaces;
using Light.Easy.Domain.Data.DTO.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Bridge.Domain.Model
{
    public class Bridges : BaseModelContext<string>, IContainsError
    {
        public List<Smes> Smeses { get; set; }
        public List<Mail> Emails { get; set; }
    }
    public class Smes
    {
        public int Type { get; set; }
        public string Mobile { get; set; }
        public string Body { get; set; }
    }

    public class Mail
    {
        public int Type { get; set; }
        public string Email { get; set; }
        public string Body { get; set; }
    }

}
