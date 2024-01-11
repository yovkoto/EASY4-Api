namespace Light.Easy.Domain.Messaging.Tools
{
    using Light.Easy.Domain.Shared.Models.Base;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Linq;
    using Light.Easy.Domain.Shared.Error;
    using static Light.Easy.Domain.Common.Constants;

    public class MessagePool
    {
        public static List<MessageEndpoint> Endpoints { get; private set; } = new List<MessageEndpoint>();

        public static void RegisterEndpoint(MessageEndpoint input)
        {
            if (MessagePool.Endpoints.Where(x => x.Id == input.Id && x.Container == input.Container).Count() > 0)
            {
                throw new EasyException(ErrorCodes.Internal.EndpointAlreadyRegistered);
            }

            MessagePool.Endpoints.Add(input);
        }

        public static MessageEndpoint Get(string container, string id)
        {
            var c = MessagePool.Endpoints.Where(x => x.Id == id && x.Container == container).FirstOrDefault();

            if (c == null)
            {
                throw new EasyException(ErrorCodes.Internal.EndpointNotRegistered);
            }

            return c;
        }
    }

    public class MessageEndpoint : BaseModel<string>
    {
        public string Container { get; set; }

        public string Url { get; set; }
    }
}
