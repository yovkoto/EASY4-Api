namespace Light.Easy.Domain.Shared.Models
{
    using Light.Easy.Domain.Shared.Brand;
    using System.Collections.Generic;

    public class LoginData
    {
        public string ConnectionId { get; set; }

        public string Username { get; set; }

        public string Password { get; set; }

        public string Brand { get; set; }

        public EEposRequestType EPOSRequestType { get; set; }

        public Stack<Reaction> ReactionStack { get; set; }
    }

    public class Reaction
    {
        public string Type { get; set; }

        public string Target { get; set; }
    }
}
