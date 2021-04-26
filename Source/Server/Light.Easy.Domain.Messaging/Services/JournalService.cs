namespace Light.Easy.Domain.Messaging.Services
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Messaging.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Messaging;
    using MassTransit;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class JournalBusService : IJournalService
    {
        private readonly IBus bus;

        public JournalBusService(IBus bus) {
            this.bus = bus;
        }

        public void Publish(EasyPrincipal principal, JournalBusRequest journal)
        {
            this.bus.Publish<JournalBusRequest>(journal, x =>
            {
                x.Headers.Set(Constants.Security.Token, principal.GetToken());
            });
        }
    }
}
