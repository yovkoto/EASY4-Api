using Light.Easy.Domain.Common;
using Light.Easy.Domain.Security;
using MassTransit;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Messaging.Requests
{
    public class RequestConsumer
    {
        public Guid ListenerId { get; set; }
    }

    public class RequestConsumerAuto<TData> where TData : class
    {
        public Guid ListenerId { get; set; }

        public EasyPrincipal Principal { get; private set; }

        public void Prepare(ConsumeContext context)
        {
            var head = context.Headers.Get<string>(Constants.Security.Token);

            if (head != null)
            {
                this.Principal = EasyPrincipal.FromToken(head);
            }
        }
    }
}
