namespace Light.Easy.Domain.Shared.Models
{
    using System.Collections.Generic;
    using Light.Easy.Domain.Shared.Brand;

    public class LoginData
    {
        public string ConnectionId { get; set; }

        public string Password { get; set; }

        public string Void { get; set; }

        public string Brand { get; set; }

        public string MSISDN { get; set; }

        public string NDC { get; set; }

        public EEposRequestType EPOSRequestType { get; set; }

        public Stack<Reaction> ReactionStack { get; set; }
    }

    public class Reaction
    {
        public string Type { get; set; }

        public string Target { get; set; }
    }
}
