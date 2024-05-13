namespace Light.Easy.Domain.Common.Configuration
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Linq;
    using static Light.Easy.Domain.Common.Constants;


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
