namespace Light.Easy.Domain.Common.Configuration
{
    using System.Collections.Generic;
    using System.Linq;

    public class ContainerMessaging
    {
        public List<MessageEndpoint> Endpoints { get; set; }

        public MessageEndpoint Get(string container, string id) => this.Endpoints
            .Where(x => x.Container == container && x.Id == id)
            .FirstOrDefault();
    }

    public class MessageEndpoint
    {
        public string Id { get; set; }

        public string Container { get; set; }

        public string Url { get; set; }
    }
}
